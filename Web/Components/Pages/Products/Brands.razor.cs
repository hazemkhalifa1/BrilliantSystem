using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using System.ComponentModel.DataAnnotations;

namespace BrilliantSystem.Web.Components.Pages.Products
{
    public partial class Brands
    {
        public StatusBar status = default!;
        public ConfirmDialog confirm = default!;

        private List<BrandDto> items = new();
        private List<SectorNameDto> sectorOptions = new();
        private bool loading = true;
        private string search = string.Empty;

        private BrandForm? editing;
        private bool isEdit;
        private bool loadingEditCategories;
        private string? modalError;
        private List<ProductCategoryDto> editCategories = new();
        private List<PendingCategory> pendingCategories = new();
        private string newCategoryName = string.Empty;
        private string newCategoryParent = string.Empty;
        private HashSet<Guid> newCategorySectors = new();
        private bool newSectorsOpen;
        private string newSectorSearch = string.Empty;

        private HashSet<Guid> expanded = new();
        private HashSet<Guid> expandedCats = new();
        private Dictionary<Guid, List<ProductCategoryDto>> brandCats = new();
        private Guid? renamingCat;
        private string renameValue = string.Empty;
        private HashSet<Guid> renameSectors = new();
        private bool renameSectorsOpen;
        private string renameSectorSearch = string.Empty;

        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;

        public void Dispose() => Loc.OnLanguageChanged -= StateHasChanged;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;
            await LoadSectors();
            await Load();
        }

        private async Task LoadSectors()
        {
            try
            {
                sectorOptions = (await Sectors.GetNamesAsync("c") ?? new())
                    .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }
            catch (ApiException ex) { status.Error(ex.Message); }
        }

        private string SectorNameOf(Guid? id)
            => id.HasValue ? sectorOptions.FirstOrDefault(s => s.Id == id.Value)?.Name ?? string.Empty : string.Empty;

        private List<string> SectorsOf(ProductCategoryDto c)
        {
            if (c.Sectors is { Count: > 0 })
                return c.Sectors
                    .Select(s => !string.IsNullOrWhiteSpace(s.Name) ? s.Name : SectorNameOf(s.Id))
                    .Where(n => !string.IsNullOrWhiteSpace(n) && n != "-")
                    .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
                    .ToList();
            return new();
        }

        private List<SectorNameDto> FilterSectorOptions(string query)
        {
            var term = query.Trim();
            if (term.Length == 0) return sectorOptions;
            return sectorOptions
                .Where(s => s.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        private static void ToggleSectorSelection(HashSet<Guid> set, Guid sectorId)
        {
            if (!set.Remove(sectorId))
                set.Add(sectorId);
        }

        private List<string> SelectedSectorNames(HashSet<Guid> ids)
            => sectorOptions
                .Where(s => ids.Contains(s.Id))
                .Select(s => s.Name)
                .ToList();

        private string SectorSummaryLabel(HashSet<Guid> ids)
        {
            var names = SelectedSectorNames(ids);
            if (names.Count == 0) return Loc.T("brands.selectSector");
            if (names.Count <= 2) return string.Join(", ", names);
            return $"{names[0]}, {names[1]} +{names.Count - 2}";
        }

        private string SectorSummaryTitle(HashSet<Guid> ids)
        {
            var names = SelectedSectorNames(ids);
            return names.Count == 0 ? Loc.T("brands.sectors") : string.Join(", ", names);
        }

        private List<BrandDto> FilteredBrands
        {
            get
            {
                var term = search.Trim();
                if (term.Length == 0) return items;
                return items.Where(b =>
                    b.Name.Contains(term, StringComparison.OrdinalIgnoreCase)).ToList();
            }
        }

        private void OnSearchInput(ChangeEventArgs e) => search = e.Value?.ToString() ?? string.Empty;

        /// <summary>
        /// Returns only root categories initially; sub-categories appear only when their parent is expanded.
        /// </summary>
        private List<(ProductCategoryDto Cat, int Depth, bool HasChildren, int ChildCount)> VisibleCategoryRows(List<ProductCategoryDto> flat)
        {
            if (flat.Count == 0) return new();

            var ids = flat.Select(c => c.Id).ToHashSet();
            var byParent = flat
                .GroupBy(c => c.ParentCategoryId.HasValue && ids.Contains(c.ParentCategoryId.Value) ? c.ParentCategoryId.Value : Guid.Empty)
                .ToDictionary(g => g.Key, g => g.OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase).ToList());

            var result = new List<(ProductCategoryDto Cat, int Depth, bool HasChildren, int ChildCount)>();
            void Walk(Guid parentKey, int depth)
            {
                if (!byParent.TryGetValue(parentKey, out var children)) return;
                foreach (var c in children)
                {
                    var childCount = byParent.TryGetValue(c.Id, out var sub) ? sub.Count : 0;
                    var hasChildren = childCount > 0;
                    result.Add((c, depth, hasChildren, childCount));
                    if (hasChildren && expandedCats.Contains(c.Id))
                        Walk(c.Id, depth + 1);
                }
            }
            Walk(Guid.Empty, 0);
            return result;
        }

        private static List<(ProductCategoryDto Cat, int Depth)> CategoryTree(List<ProductCategoryDto> flat)
            => BuildTree(flat, c => c.Id, c => c.ParentCategoryId, c => c.Name);

        private static List<(PendingCategory Cat, int Depth)> PendingCategoryTree(List<PendingCategory> flat)
            => BuildTree(flat, p => p.TempId, p => p.ParentTempId, p => p.Name);

        /// <summary>Orders a flat hierarchy depth-first (roots first), each item with its tree depth.</summary>
        private static List<(T Item, int Depth)> BuildTree<T>(
            List<T> flat,
            Func<T, Guid> getId,
            Func<T, Guid?> getParent,
            Func<T, string> getName)
        {
            if (flat.Count == 0) return new();
            var byParent = flat.GroupBy(x => getParent(x) ?? Guid.Empty)
                .ToDictionary(g => g.Key, g => g.OrderBy(getName, StringComparer.OrdinalIgnoreCase).ToList());
            var result = new List<(T Item, int Depth)>(flat.Count);
            void Dfs(Guid? parent, int depth)
            {
                if (!byParent.TryGetValue(parent ?? Guid.Empty, out var children)) return;
                foreach (var item in children)
                {
                    result.Add((item, depth));
                    Dfs(getId(item), depth + 1);
                }
            }
            Dfs(null, 0);
            if (result.Count < flat.Count)
            {
                var seen = result.Select(r => getId(r.Item)).ToHashSet();
                result.AddRange(flat.Where(x => !seen.Contains(getId(x)))
                    .OrderBy(getName, StringComparer.OrdinalIgnoreCase)
                    .Select(x => (x, 0)));
            }
            return result;
        }

        private static string DepthPrefix(int depth) => depth <= 0 ? string.Empty : string.Concat(Enumerable.Repeat("— ", depth));

        private async Task Load()
        {
            loading = true;
            try { items = (await Api.GetAllAsync(pageSize: 200))?.Items ?? new(); }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { loading = false; StateHasChanged(); }
        }

        private void OpenCreate()
        {
            if (!CanCreate) return;
            isEdit = false;
            loadingEditCategories = false;
            modalError = null;
            pendingCategories = new();
            ResetCategoryInput();
            editing = new BrandForm();
        }

        private void CloseEditor()
        {
            editing = null;
            modalError = null;
            CancelRename();
        }

        private async Task OpenEdit(BrandDto b)
        {
            if (!CanUpdate) return;
            isEdit = true;
            loadingEditCategories = true;
            modalError = null;
            editCategories = new();
            pendingCategories = new();
            ResetCategoryInput();
            CancelRename();
            editing = new BrandForm { Id = b.Id, Name = b.Name };
            await LoadBrandCategories(b.Id);
        }

        private async Task LoadBrandCategories(Guid brandId)
        {
            loadingEditCategories = true;
            try
            {
                var loaded = (await Categories.GetAllAsync(brandId: brandId, pageSize: 200))?.Items ?? new();
                editCategories = loaded;
                brandCats[brandId] = loaded;
            }
            catch (ApiException ex) { modalError = ex.Message; }
            finally { loadingEditCategories = false; StateHasChanged(); }
        }

        private async Task Save()
        {
            if (editing is null) return;
            modalError = null;

            try
            {
                if (isEdit) await Api.UpdateAsync(editing.Id, editing.Name);
                else
                {
                    await Api.CreateAsync(editing.Name);

                    if (pendingCategories.Count > 0)
                    {
                        var created = (await Api.GetAllAsync(search: editing.Name, pageSize: 200))
                            ?.Items?.FirstOrDefault(b => string.Equals(b.Name, editing.Name, StringComparison.OrdinalIgnoreCase));
                        if (created is not null)
                            await MaterializePendingCategories(created.Id);
                    }
                    pendingCategories = new();
                }
                status.Success(isEdit ? Loc.T("brands.updated") : Loc.T("brands.created"));
                editing = null;
                await Load();
            }
            catch (ApiException ex) { modalError = ex.Message; }
        }

        /// <summary>Creates pending categories depth-by-depth so sub-categories resolve their real parent IDs.</summary>
        private async Task MaterializePendingCategories(Guid brandId)
        {
            var idMap = new Dictionary<Guid, Guid>();
            var byDepth = PendingCategoryTree(pendingCategories).GroupBy(x => x.Depth).OrderBy(g => g.Key);

            foreach (var level in byDepth)
            {
                foreach (var (p, _) in level)
                {
                    Guid? realParentId = p.ParentTempId.HasValue && idMap.TryGetValue(p.ParentTempId.Value, out var mapped)
                        ? mapped
                        : null;
                    await Categories.CreateAsync(p.Name, brandId, p.SectorIds, realParentId);
                }

                if (level.Key < byDepth.Max(g => g.Key))
                {
                    var createdCats = (await Categories.GetAllAsync(brandId: brandId, pageSize: 200))?.Items ?? new();
                    foreach (var (p, _) in level)
                    {
                        Guid? realParentId = p.ParentTempId.HasValue && idMap.TryGetValue(p.ParentTempId.Value, out var mapped)
                            ? mapped
                            : null;
                        var match = createdCats.FirstOrDefault(c =>
                            c.ParentCategoryId == realParentId &&
                            string.Equals(c.Name, p.Name, StringComparison.OrdinalIgnoreCase));
                        if (match is not null)
                            idMap[p.TempId] = match.Id;
                    }
                }
            }
        }

        private void SelectParent(Guid parentId)
        {
            newCategoryParent = parentId.ToString();
            modalError = null;
        }

        private async Task OnModalCategoryKey(KeyboardEventArgs e)
        {
            if (e.Key == "Enter") await AddCategory();
        }

        private async Task AddCategory()
        {
            modalError = null;
            var name = newCategoryName.Trim();
            if (name.Length == 0) return;

            Guid? parentId = Guid.TryParse(newCategoryParent, out var pid) && pid != Guid.Empty ? pid : null;
            var sectorIds = newCategorySectors.ToList();

            if (isEdit)
            {
                if (editing is null) return;
                if (editCategories.Any(c => c.ParentCategoryId == parentId && c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    modalError = Loc.T("products.categoryDuplicate");
                    return;
                }

                try
                {
                    await Categories.CreateAsync(name, editing.Id, sectorIds, parentId);
                    status.Success(Loc.T("brands.categoryCreated"));
                    ResetCategoryInput();
                    await LoadBrandCategories(editing.Id);
                }
                catch (ApiException ex) { modalError = ex.Message; }
            }
            else
            {
                if (pendingCategories.Any(c => c.ParentTempId == parentId && c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
                {
                    modalError = Loc.T("products.categoryDuplicate");
                    return;
                }
                pendingCategories.Add(new PendingCategory { Name = name, ParentTempId = parentId, SectorIds = sectorIds });
                ResetCategoryInput();
                StateHasChanged();
            }
        }

        private void RemovePending(Guid tempId)
        {
            var toRemove = new HashSet<Guid> { tempId };
            var added = true;
            while (added)
            {
                added = false;
                foreach (var p in pendingCategories)
                {
                    if (p.ParentTempId.HasValue && toRemove.Contains(p.ParentTempId.Value) && toRemove.Add(p.TempId))
                        added = true;
                }
            }

            pendingCategories.RemoveAll(p => toRemove.Contains(p.TempId));
            if (Guid.TryParse(newCategoryParent, out var selected) && toRemove.Contains(selected))
                newCategoryParent = string.Empty;
            StateHasChanged();
        }

        private Task AskDelete(BrandDto b)
        {
            if (!CanDelete) return Task.CompletedTask;
            return InvokeAsync(() => confirm.Show(Loc.T("brands.deleteTitle"), Loc.T("brands.deleteConfirm", b.Name), async () =>
            {
                try
                {
                    await Api.DeleteAsync(b.Id);
                    status.Success(Loc.T("brands.deleted"));
                    expanded.Remove(b.Id);
                    brandCats.Remove(b.Id);
                    await Load();
                }
                catch (ApiException ex) { status.Error(ex.Message); }
            }));
        }

        private Task AskDeleteCategory(ProductCategoryDto c)
        {
            if (editing is null) return Task.CompletedTask;
            return InvokeAsync(() => confirm.Show(Loc.T("brands.deleteCategoryTitle"), Loc.T("brands.deleteCategoryConfirm", c.Name), async () =>
            {
                try
                {
                    await Categories.DeleteAsync(c.Id);
                    status.Success(Loc.T("brands.categoryDeleted"));
                    if (renamingCat == c.Id) CancelRename();
                    expandedCats.Remove(c.Id);
                    if (Guid.TryParse(newCategoryParent, out var selected) && selected == c.Id)
                        newCategoryParent = string.Empty;
                    await LoadBrandCategories(editing.Id);
                }
                catch (ApiException ex) { modalError = ex.Message; }
            }));
        }

        private void ResetCategoryInput()
        {
            newCategoryName = string.Empty;
            newCategoryParent = string.Empty;
            newCategorySectors.Clear();
            newSectorsOpen = false;
            newSectorSearch = string.Empty;
        }

        private async Task ToggleExpand(BrandDto b)
        {
            if (!expanded.Remove(b.Id))
            {
                expanded.Add(b.Id);
                renamingCat = null;
                await ReloadBrandCats(b.Id);
                // Collapse all sub-categories for this brand so only root categories show initially.
                if (brandCats.TryGetValue(b.Id, out var cats))
                {
                    foreach (var c in cats)
                        expandedCats.Remove(c.Id);
                }
            }
        }

        private void ToggleCategoryExpand(Guid categoryId)
        {
            if (!expandedCats.Remove(categoryId))
                expandedCats.Add(categoryId);
        }

        private async Task ReloadBrandCats(Guid brandId)
        {
            try { brandCats[brandId] = (await Categories.GetAllAsync(brandId: brandId, pageSize: 200))?.Items ?? new(); }
            catch (ApiException ex) { status.Error(ex.Message); }
        }

        private void StartRename(ProductCategoryDto c)
        {
            renamingCat = c.Id;
            renameValue = c.Name;
            renameSectors = c.Sectors.Select(s => s.Id).Where(id => id != Guid.Empty).ToHashSet();
            renameSectorsOpen = false;
            renameSectorSearch = string.Empty;
        }

        private void CancelRename()
        {
            renamingCat = null;
            renameValue = string.Empty;
            renameSectors.Clear();
            renameSectorsOpen = false;
            renameSectorSearch = string.Empty;
        }

        private void OnRenameKey(Guid brandId, KeyboardEventArgs e)
        {
            if (e.Key == "Enter") _ = SaveRename(brandId);
            else if (e.Key == "Escape") CancelRename();
        }

        private async Task SaveRename(Guid brandId)
        {
            if (renamingCat is null) return;
            var name = renameValue.Trim();
            if (name.Length == 0) return;

            var cats = brandCats.TryGetValue(brandId, out var list) ? list : editCategories;
            var current = cats.FirstOrDefault(c => c.Id == renamingCat.Value)
                ?? editCategories.FirstOrDefault(c => c.Id == renamingCat.Value);
            if (cats.Any(c => c.Id != renamingCat && c.ParentCategoryId == current?.ParentCategoryId && c.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                modalError = Loc.T("products.categoryDuplicate");
                return;
            }

            try
            {
                // preserve the current parent: the API treats a missing/null parent
                // as "make it a root category", which would flatten sub-categories.
                await Categories.UpdateAsync(renamingCat.Value, name, brandId, renameSectors.ToList(), current?.ParentCategoryId);
                status.Success(Loc.T("brands.categoryUpdated"));
                CancelRename();
                if (editing is not null && editing.Id == brandId)
                    await LoadBrandCategories(brandId);
                else
                    await ReloadBrandCats(brandId);
                StateHasChanged();
            }
            catch (ApiException ex) { modalError = ex.Message; }
        }

        private sealed class BrandForm
        {
            public Guid Id { get; set; }

            [Required(ErrorMessage = "Name is required.")]
            public string Name { get; set; } = string.Empty;
        }

        private sealed class PendingCategory
        {
            public Guid TempId { get; set; } = Guid.NewGuid();
            public string Name { get; set; } = string.Empty;
            public List<Guid> SectorIds { get; set; } = new();
            public Guid? ParentTempId { get; set; }
        }

        private bool CanView => Easy("Inventory.Brands.View");
        private bool CanCreate => Easy("Inventory.Brands.Create");
        private bool CanUpdate => Easy("Inventory.Brands.Update");
        private bool CanDelete => Easy("Inventory.Brands.Delete");
        private bool Easy(string p) => AuthState.CurrentUser?.HasClaim("permission", p) ?? false;

    }
}
