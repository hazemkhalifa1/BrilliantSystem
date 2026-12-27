using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.ComponentModel.DataAnnotations;

namespace BrilliantSystem.Web.Components.Pages.Products
{
    public partial class Products
    {
        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;
        public StatusBar status = default!;
        public ConfirmDialog confirm = default!;

        private List<ProductListItem> items = new();
        private List<BrandDto> brandOptions = new();
        private List<SectorDto> allSectors = new();
        private Dictionary<Guid, List<SectorDto>> sectorChildren = new();
        private HashSet<string> expandedSectors = new();
        private List<WarehouseNameDto> warehouseOptions = new();
        private bool loading = true;
        private bool exporting;
        private string search = string.Empty;

        private int page = 1;
        private int pageSize = 20;
        private int total;
        private int totalPages;
        private static readonly int[] PageSizes = { 10, 20, 50, 100 };

        private string typeFilter = string.Empty;
        private string brandFilter = string.Empty;
        private string sectorFilter = string.Empty;
        private string categoryFilter = string.Empty;
        private string sortBy = "name";
        private bool sortDescending;

        private bool hasFilters => !string.IsNullOrWhiteSpace(search)
                                   || !string.IsNullOrWhiteSpace(typeFilter)
                                   || !string.IsNullOrWhiteSpace(sectorFilter)
                                   || !string.IsNullOrWhiteSpace(brandFilter)
                                   || !string.IsNullOrWhiteSpace(categoryFilter);

        private Guid? BrandFilterId
            => Guid.TryParse(brandFilter, out var id) && id != Guid.Empty ? id : null;

        private Guid? SectorFilterId
            => Guid.TryParse(sectorFilter, out var id) && id != Guid.Empty ? id : null;

        private Guid? CategoryFilterId
            => Guid.TryParse(categoryFilter, out var id) && id != Guid.Empty ? id : null;

        // Sector drill-down: roots are always visible; picking a sector selects it
        // for filtering and reveals its sub-sectors on the next row.
        private void RebuildSectorChildrenMap()
        {
            sectorChildren = allSectors
                .GroupBy(s => s.ParentSectorId ?? Guid.Empty)
                .ToDictionary(g => g.Key, g => g.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToList());
        }

        /// <summary>Depth-first sector chips list that only descends into expanded sectors.</summary>
        private List<(SectorDto Sector, int Depth)> VisibleFilterSectors()
        {
            var result = new List<(SectorDto Sector, int Depth)>();
            void Dfs(Guid parent, int depth)
            {
                if (!sectorChildren.TryGetValue(parent, out var children)) return;
                foreach (var s in children)
                {
                    result.Add((s, depth));
                    if (expandedSectors.Contains(s.Id.ToString())) Dfs(s.Id, depth + 1);
                }
            }
            Dfs(Guid.Empty, 0);
            // safety net: orphans (broken parent chain) still appear, unindented
            if (result.Count < allSectors.Count)
            {
                var seen = result.Select(r => r.Sector.Id).ToHashSet();
                result.AddRange(allSectors
                    .Where(s => !seen.Contains(s.Id)
                                && (!s.ParentSectorId.HasValue
                                    || !allSectors.Any(p => p.Id == s.ParentSectorId.Value)))
                    .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
                    .Select(s => (s, 0)));
            }
            return result;
        }

        // Filter-side categories: shown only after a brand is picked, and then they
        // are that brand's categories. Sub-levels reveal line by line as you pick.
        private List<ProductCategoryName> filterCategoryOptions = new();
        // Sub-category chips reveal progressively: a category's children are shown
        // only after it is picked, and its chain stays expanded while selected.
        private HashSet<string> expandedCats = new();
        private Dictionary<Guid, List<ProductCategoryName>> catChildren = new();

        private void RebuildCategoryChildrenMap()
        {
            catChildren = filterCategoryOptions
                .GroupBy(c => c.ParentCategoryId ?? Guid.Empty)
                .ToDictionary(g => g.Key, g => g.OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase).ToList());
        }

        /// <summary>Depth-first chips list that only descends into expanded categories.</summary>
        private List<(ProductCategoryName Cat, int Depth)> VisibleFilterCategories()
        {
            var result = new List<(ProductCategoryName Cat, int Depth)>();
            void Dfs(Guid parent, int depth)
            {
                if (!catChildren.TryGetValue(parent, out var children)) return;
                foreach (var c in children)
                {
                    result.Add((c, depth));
                    if (expandedCats.Contains(c.Id.ToString())) Dfs(c.Id, depth + 1);
                }
            }
            Dfs(Guid.Empty, 0);
            // safety net: orphans (broken parent chain) still appear, unindented
            if (result.Count < filterCategoryOptions.Count)
            {
                var seen = result.Select(r => r.Cat.Id).ToHashSet();
                result.AddRange(filterCategoryOptions
                    .Where(c => !seen.Contains(c.Id)
                                && (!c.ParentCategoryId.HasValue
                                    || !filterCategoryOptions.Any(p => p.Id == c.ParentCategoryId.Value)))
                    .OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                    .Select(c => (c, 0)));
            }
            return result;
        }

        private ProductForm? editing;
        private bool isEdit;
        private List<ProductCategoryName> formCategoryOptions = new();
        private List<ProductNameDto> productOptions = new();

        private async Task<List<ProductCategoryName>> LoadCategoryOptions(Guid brandId, Guid? sectorId = null)
        {
            if (brandId == Guid.Empty) return new();
            return await Categories.GetNamesAsync(brandId, sectorId) ?? new();
        }

        /// <summary>Orders a flat category list depth-first (roots first), each item with its tree depth.</summary>
        private static List<(ProductCategoryName Cat, int Depth)> CategoryOptionsTree(List<ProductCategoryName> flat)
        {
            if (flat.Count == 0) return new();
            var byParent = flat.GroupBy(c => c.ParentCategoryId ?? Guid.Empty)
                .ToDictionary(g => g.Key, g => g.OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase).ToList());
            var result = new List<(ProductCategoryName Cat, int Depth)>(flat.Count);
            void Dfs(Guid? parent, int depth)
            {
                if (!byParent.TryGetValue(parent ?? Guid.Empty, out var children)) return;
                foreach (var c in children)
                {
                    result.Add((c, depth));
                    Dfs(c.Id, depth + 1);
                }
            }
            Dfs(null, 0);
            // safety net: orphans (broken parent chain) still appear, unindented
            if (result.Count < flat.Count)
            {
                var seen = result.Select(r => r.Cat.Id).ToHashSet();
                result.AddRange(flat.Where(c => !seen.Contains(c.Id))
                    .OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase)
                    .Select(c => (c, 0)));
            }
            return result;
        }

        /// <summary>Indentation marker for sub-categories in dropdowns and chips.</summary>
        private static string DepthPrefix(int depth) => depth <= 0 ? string.Empty : string.Concat(Enumerable.Repeat("— ", depth));

        private async Task OnFormBrandChanged(ChangeEventArgs e)
        {
            if (editing is null) return;
            editing.BrandId = Guid.TryParse(e.Value?.ToString(), out var id) ? id : Guid.Empty;
            editing.CategoryIdString = string.Empty;
            formCategoryOptions = await LoadCategoryOptions(editing.BrandId);
        }

        private void OnFormCategoryChanged(ChangeEventArgs e)
        {
            if (editing is null) return;
            editing.CategoryIdString = e.Value?.ToString() ?? string.Empty;
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;
            try
            {
                brandOptions = (await Brands.GetAllAsync(pageSize: 200))?.Items ?? new();
                allSectors = (await SectorApi.GetAllAsync(pageSize: 200))?.Items ?? new();
                RebuildSectorChildrenMap();
                warehouseOptions = await Warehouses.GetNamesAsync() ?? new();
                await ReloadFilterCategoryOptions();
                productOptions = await Api.GetNamesAsync() ?? new();
            }
            catch { }
            await Load();
        }

        private async Task Load()
        {
            loading = true;
            try
            {
                var res = await Api.GetAllAsync(
                    search,
                    page,
                    pageSize,
                    brandId: BrandFilterId,
                    categoryId: CategoryFilterId,
                    productType: string.IsNullOrWhiteSpace(typeFilter) ? null : typeFilter,
                    sectorId: SectorFilterId,
                    sortBy: sortBy,
                    sortDescending: sortDescending);

                items = res?.Items ?? new();
                total = res?.TotalCount ?? 0;
                totalPages = res?.TotalPages ?? 0;
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { loading = false; }

            // a delete on the last page can leave us past the end
            if (page > 1 && totalPages > 0 && page > totalPages)
            {
                page = totalPages;
                await Load();
                return;
            }

            StateHasChanged();
        }

        private async Task ExportExcel()
        {
            if (exporting) return;
            exporting = true;
            StateHasChanged();
            try
            {
                var bytes = await Api.ExportAllAsync(
                    string.IsNullOrWhiteSpace(search) ? null : search,
                    BrandFilterId,
                    string.IsNullOrWhiteSpace(typeFilter) ? null : typeFilter,
                    sortBy,
                    sortDescending,
                    SectorFilterId);
                var base64 = Convert.ToBase64String(bytes);
                var fileName = $"Products_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                await JS.InvokeVoidAsync("brilliant.downloadFile", fileName, base64, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            catch (Exception ex) { status.Error(ex.Message); }
            finally { exporting = false; StateHasChanged(); }
        }

        private void OpenCreate()
        {
            if (!CanCreate) return;
            isEdit = false;
            formCategoryOptions = new();
            editing = new ProductForm();
        }

        private async Task OpenEdit(ProductListItem p)
        {
            if (!CanUpdate) return;
            isEdit = true;
            formCategoryOptions = await LoadCategoryOptions(p.BrandId);
            editing = new ProductForm
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                ExternalCode = p.ExternalCode,
                InternalCode = p.InternalCode,
                PurchasePrice = p.PurchasePrice,
                SellingPrice = p.SellingPrice,
                ProductType = p.ProductType,
                BrandName = p.BrandName,
                BrandId = p.BrandId,
                CategoryIdString = p.CategoryId?.ToString() ?? string.Empty
            };

            try
            {
                // The paged list no longer returns Description/ExternalCode (ProductIndexDto),
                // so pull the full product to avoid wiping them on save.
                var full = await Api.GetByIdAsync(p.Id);
                if (full is not null)
                {
                    editing.Description = full.Description;
                    editing.ExternalCode = full.ExternalCode;
                    editing.AdditionalItems = (full.AdditionalItems ?? new())
                        .Select(a => new AdditionalItemRow { Id = a.Id, Name = a.Name, InternalCode = a.InternalCode })
                        .ToList();
                    if (formCategoryOptions.Count == 0 && p.CategoryId.HasValue)
                    {
                        // stale options (brand lost its categories since) — keep the saved value visible
                        formCategoryOptions.Add(new ProductCategoryName { Id = p.CategoryId.Value, Name = full.CategoryName });
                    }
                }
            }
            catch (ApiException ex) { status.Error(ex.Message); }

            try
            {
                var stockRows = await StockApi.GetAllAsync(p.Id.ToString());
                if (stockRows?.Items is not null)
                    foreach (var s in stockRows.Items)
                        if (s.ProductId != Guid.Empty)
                            editing.StockRows.Add(new StockRowInput { WarehouseId = s.WarehouseId, Stock = s.Stock });
            }
            catch (ApiException ex) { status.Error(ex.Message); }
        }

        private void AddStockRow() => editing?.StockRows.Add(new StockRowInput());

        private void AddAdditionalItem(ChangeEventArgs e)
        {
            if (editing is null) return;
            var raw = e.Value?.ToString() ?? string.Empty;
            if (string.IsNullOrWhiteSpace(raw)) return; // placeholder re-selected
            var id = Guid.TryParse(raw, out var gid) && gid != Guid.Empty ? gid : Guid.Empty;
            if (id == Guid.Empty || editing.AdditionalItems.Any(a => a.Id == id) || id == editing.Id) return;
            var source = productOptions.FirstOrDefault(p => p.Id == id);
            if (source is null) return;
            editing.AdditionalItems.Add(new AdditionalItemRow { Id = id, Name = source.Name });
            // options list excludes existing ids, so just show an empty picker again
        }

        private async Task Save()
        {
            if (editing is null) return;
            try
            {
                if (editing.BrandId == Guid.Empty)
                    throw new ApiException(Loc.T("products.brandRequired"));

                // Brand defines categories -> must pick one; brand without categories -> brand only.
                var categoryId = editing.CategoryId;
                if (formCategoryOptions.Count > 0 && !categoryId.HasValue)
                    throw new ApiException(Loc.T("products.categoryRequired"));

                var req = new ProductSaveRequest
                {
                    Name = editing.Name,
                    Description = editing.Description,
                    ExternalCode = editing.ExternalCode,
                    InternalCode = editing.InternalCode,
                    PurchasePrice = editing.PurchasePrice,
                    SellingPrice = editing.SellingPrice,
                    BrandId = editing.BrandId,
                    CategoryId = categoryId,
                    ProductType = editing.ProductType,
                    AdditionalItemIds = editing.AdditionalItems.Select(a => a.Id).ToList(),
                    ProductWarehouseDtos = editing.StockRows
                        .Where(r => r.WarehouseId != Guid.Empty)
                        .Select(r => new WarehouseStockInput { WarehouseId = r.WarehouseId, Stock = r.Stock })
                        .ToList()
                };

                if (isEdit) await Api.UpdateAsync(editing.Id, req);
                else await Api.CreateAsync(req);

                status.Success(isEdit ? Loc.T("products.updated") : Loc.T("products.created"));
                editing = null;
                await Load();
            }
            catch (ApiException ex) { status.Error(ex.Message + FormatErrors(ex)); }
            catch (FormatException) { status.Error(Loc.T("products.invalidGuid")); }
        }

        private void CloseEditor() => editing = null;

        private Task AskDelete(ProductListItem p)
        {
            if (!CanDelete) return Task.CompletedTask;
            return InvokeAsync(() => confirm.Show(Loc.T("products.deleteTitle"), Loc.T("products.deleteConfirm", p.Name), async () =>
            {
                try { await Api.DeleteAsync(p.Id); status.Success(Loc.T("products.deleted")); await Load(); }
                catch (ApiException ex) { status.Error(ex.Message); }
            }));
        }

        private async Task GoToPage(int p) { page = p; await Load(); }

        private async Task ToggleSort(string column)
        {
            if (string.Equals(sortBy, column, StringComparison.OrdinalIgnoreCase))
            {
                sortDescending = !sortDescending;
            }
            else
            {
                sortBy = column;
                sortDescending = false;
            }

            page = 1;
            await Load();
        }

        private string SortMark(string column)
            => string.Equals(sortBy, column, StringComparison.OrdinalIgnoreCase)
                ? (sortDescending ? "is-desc" : "is-asc")
                : "is-none";

        private string SortClass(string column)
            => string.Equals(sortBy, column, StringComparison.OrdinalIgnoreCase) ? "th-sort--active" : string.Empty;

        private string AriaSort(string column)
            => string.Equals(sortBy, column, StringComparison.OrdinalIgnoreCase)
                ? (sortDescending ? "descending" : "ascending")
                : "none";

        private async Task ToggleType(string value)
        {
            typeFilter = typeFilter == value ? string.Empty : value;
            page = 1;
            await Load();
        }

        private async Task ToggleBrand(string id)
        {
            brandFilter = brandFilter == id ? string.Empty : id;
            // the category chip list follows the selected brand; reset an impossible pick
            categoryFilter = string.Empty;
            expandedCats.Clear();
            await ReloadFilterCategoryOptions();
            page = 1;
            await Load();
        }

        private async Task ToggleSector(string id)
        {
            if (sectorFilter == id)
            {
                // deselect: hide its sub-sectors
                sectorFilter = string.Empty;
                expandedSectors.Remove(id);
            }
            else
            {
                sectorFilter = id;
                // show only the chain leading to the picked sector; its sub-sectors
                // appear on the row below and stay visible while it is selected
                var byId = allSectors.ToDictionary(s => s.Id.ToString(), s => s);
                var chain = new HashSet<string>();
                var cur = id;
                while (cur is not null && byId.TryGetValue(cur, out var s))
                {
                    chain.Add(cur);
                    cur = s.ParentSectorId?.ToString();
                }
                expandedSectors = chain;
            }
            await ReloadFilterCategoryOptions();
            page = 1;
            await Load();
        }

        private async Task ToggleCategory(string id)
        {
            if (categoryFilter == id)
            {
                categoryFilter = string.Empty;
                // deselecting a category collapses its own children
                expandedCats.Remove(id);
            }
            else
            {
                categoryFilter = id;
                // show only the chain leading to the picked category (it stays expanded below)
                var byId = filterCategoryOptions.ToDictionary(c => c.Id.ToString(), c => c);
                var chain = new HashSet<string>();
                var cur = id;
                while (cur is not null && byId.TryGetValue(cur, out var cat))
                {
                    chain.Add(cur);
                    cur = cat.ParentCategoryId?.ToString();
                }
                expandedCats = chain;
            }
            page = 1;
            await Load();
        }

        private async Task SetPageSize(int size)
        {
            pageSize = size;
            page = 1;
            await Load();
        }

        private static string ChipClass(string activeValue, string chipValue)
            => activeValue == chipValue ? "is-active" : string.Empty;

        private static bool IsChipActive(string activeValue, string chipValue)
            => activeValue == chipValue;

        private async Task ReloadFilterCategoryOptions()
        {
            // no brand picked -> the whole category filter stays hidden
            filterCategoryOptions = BrandFilterId.HasValue
                ? SectorFilterId.HasValue ? await Categories.GetNamesAsync(BrandFilterId.Value, SectorFilterId.Value) ?? new()
                : await Categories.GetNamesAsync(BrandFilterId.Value) ?? new() : new();
            RebuildCategoryChildrenMap();
        }

        private async Task ClearFilters()
        {
            search = string.Empty;
            typeFilter = string.Empty;
            sectorFilter = string.Empty;
            brandFilter = string.Empty;
            categoryFilter = string.Empty;
            expandedCats.Clear();
            expandedSectors.Clear();
            await ReloadFilterCategoryOptions();
            page = 1;
            await Load();
        }

        private Timer? debounce;
        private void OnSearchInput(ChangeEventArgs e)
        {
            search = e.Value?.ToString() ?? string.Empty;
            debounce?.Dispose();
            debounce = new Timer(async _ =>
            {
                page = 1;
                await InvokeAsync(async () => await Load());
            }, null, 400, Timeout.Infinite);
        }

        private static string FormatErrors(ApiException ex)
            => ex.Errors.Count > 0 ? " | " + string.Join("; ", ex.Errors) : string.Empty;

        private sealed class ProductForm
        {
            public Guid Id { get; set; }
            [Required(ErrorMessage = "Name is required.")]
            public string Name { get; set; } = string.Empty;
            public string Description { get; set; } = string.Empty;
            public string ExternalCode { get; set; } = string.Empty;
            public string InternalCode { get; set; } = string.Empty;
            public decimal PurchasePrice { get; set; }
            public decimal SellingPrice { get; set; }
            public string ProductType { get; set; } = "FinalProduct";
            public string BrandName { get; set; } = string.Empty;
            public Guid BrandId { get; set; }
            public string CategoryIdString { get; set; } = string.Empty;

            public Guid? CategoryId
                => Guid.TryParse(CategoryIdString, out var id) && id != Guid.Empty ? id : null;

            public List<StockRowInput> StockRows { get; set; } = new();
            public List<AdditionalItemRow> AdditionalItems { get; set; } = new();
        }

        private sealed class StockRowInput
        {
            public Guid WarehouseId { get; set; }
            public decimal Stock { get; set; }
        }

        private sealed class AdditionalItemRow
        {
            public Guid Id { get; set; }
            public string Name { get; set; } = string.Empty;
            public string InternalCode { get; set; } = string.Empty;
        }

        private bool CanView => Easy("Inventory.Products.View");
        private bool CanViewPrice => Easy("Inventory.Products.ViewPrice");
        private bool CanCreate => Easy("Inventory.Products.Create");
        private bool CanUpdate => Easy("Inventory.Products.Update");
        private bool CanDelete => Easy("Inventory.Products.Delete");
        private bool Easy(string p) => AuthState.CurrentUser?.HasClaim("permission", p) ?? false;

    }
}
