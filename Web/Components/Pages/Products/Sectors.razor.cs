using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;

namespace BrilliantSystem.Web.Components.Pages.Products
{
    public partial class Sectors
    {
        public StatusBar status = default!;
        public ConfirmDialog confirm = default!;

        private List<SectorDto> items = new();
        private bool loading = true;
        private string search = string.Empty;

        private SectorForm? editing;
        private bool isEdit;
        private string? modalError;

        private HashSet<Guid> expanded = new();

        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;

        public void Dispose() => Loc.OnLanguageChanged -= StateHasChanged;

        private bool CanView => Easy("Inventory.Products.View");
        private bool CanCreate => Easy("Inventory.Products.Create");
        private bool CanUpdate => Easy("Inventory.Products.Update");
        private bool CanDelete => Easy("Inventory.Products.Delete");
        private bool Easy(string p) => AuthState.CurrentUser?.HasClaim("permission", p) ?? false;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;
            await Load();
        }

        private async Task Load()
        {
            loading = true;
            try { items = (await Api.GetAllAsync(pageSize: 500))?.Items ?? new(); }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { loading = false; StateHasChanged(); }
        }

        private List<SectorDto> FilteredSectors
        {
            get
            {
                var term = search.Trim();
                if (term.Length > 0)
                    return items
                        .Where(s => s.Name.Contains(term, StringComparison.OrdinalIgnoreCase))
                        .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
                        .ToList();

                var ids = items.Select(s => s.Id).ToHashSet();
                return items
                    .Where(s => s.ParentSectorId is not Guid parent || !ids.Contains(parent))
                    .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
                    .ToList();
            }
        }

        private int DirectChildCount(Guid id) => items.Count(s => s.ParentSectorId == id);

        private List<(SectorDto Sector, int Depth, bool HasChildren, int ChildCount)> VisibleChildRows(Guid parentId)
        {
            var result = new List<(SectorDto, int, bool, int)>();
            void Walk(Guid id, int depth)
            {
                foreach (var child in items
                    .Where(s => s.ParentSectorId == id)
                    .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase))
                {
                    var count = DirectChildCount(child.Id);
                    var hasChildren = count > 0;
                    result.Add((child, depth, hasChildren, count));
                    if (hasChildren && expanded.Contains(child.Id))
                        Walk(child.Id, depth + 1);
                }
            }

            Walk(parentId, 0);
            return result;
        }

        private void ToggleExpand(SectorDto sector)
        {
            if (!expanded.Remove(sector.Id))
                expanded.Add(sector.Id);
        }

        private List<(SectorDto Sector, int Depth)> ParentOptions
        {
            get
            {
                var excluded = new HashSet<Guid>();
                if (editing is { Id: var id } && id != Guid.Empty)
                {
                    excluded.Add(id);
                    var added = true;
                    while (added)
                    {
                        added = false;
                        foreach (var s in items)
                        {
                            if (s.ParentSectorId is Guid parent && excluded.Contains(parent) && excluded.Add(s.Id))
                                added = true;
                        }
                    }
                }

                return BuildTree(items.Where(s => !excluded.Contains(s.Id)).ToList());
            }
        }

        private static string DepthPrefix(int depth) => depth <= 0 ? string.Empty : string.Concat(Enumerable.Repeat("— ", depth));

        private static List<(SectorDto Sector, int Depth)> BuildTree(List<SectorDto> flat)
        {
            if (flat.Count == 0) return new();

            var byParent = flat.GroupBy(s => s.ParentSectorId ?? Guid.Empty)
                .ToDictionary(g => g.Key, g => g.OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase).ToList());

            var result = new List<(SectorDto, int)>(flat.Count);
            void Dfs(Guid? parent, int depth)
            {
                if (!byParent.TryGetValue(parent ?? Guid.Empty, out var children)) return;
                foreach (var sector in children)
                {
                    result.Add((sector, depth));
                    Dfs(sector.Id, depth + 1);
                }
            }

            Dfs(null, 0);

            // Orphans (broken parent chain) still appear at the root level.
            if (result.Count < flat.Count)
            {
                var seen = result.Select(r => r.Item1.Id).ToHashSet();
                result.AddRange(flat.Where(s => !seen.Contains(s.Id))
                    .OrderBy(s => s.Name, StringComparer.OrdinalIgnoreCase)
                    .Select(s => (s, 0)));
            }

            return result;
        }

        private void OnSearchInput(ChangeEventArgs e) => search = e.Value?.ToString() ?? string.Empty;

        private void OpenCreate()
        {
            if (!CanCreate) return;
            isEdit = false;
            modalError = null;
            editing = new SectorForm();
        }

        private void OpenEdit(SectorDto sector)
        {
            if (!CanUpdate) return;
            isEdit = true;
            modalError = null;
            editing = new SectorForm
            {
                Id = sector.Id,
                Name = sector.Name,
                ParentSectorId = sector.ParentSectorId
            };
        }

        private void CloseEditor()
        {
            editing = null;
            modalError = null;
        }

        private async Task Save()
        {
            if (editing is null) return;
            modalError = null;
            try
            {
                if (isEdit)
                    await Api.UpdateAsync(editing.Id, editing.Name.Trim(), editing.ParentSectorId);
                else
                    await Api.CreateAsync(editing.Name.Trim(), editing.ParentSectorId);

                status.Success(isEdit ? Loc.T("sectors.updated") : Loc.T("sectors.created"));
                editing = null;
                await Load();
            }
            catch (ApiException ex) { modalError = ex.Message; }
        }

        private Task AskDelete(SectorDto sector)
        {
            if (!CanDelete) return Task.CompletedTask;
            return InvokeAsync(() => confirm.Show(Loc.T("sectors.deleteTitle"), Loc.T("sectors.deleteConfirm", sector.Name), async () =>
            {
                try
                {
                    await Api.DeleteAsync(sector.Id);
                    status.Success(Loc.T("sectors.deleted"));
                    expanded.Remove(sector.Id);
                    await Load();
                }
                catch (ApiException ex) { status.Error(ex.Message); }
            }));
        }

        private sealed class SectorForm
        {
            public Guid Id { get; set; }

            [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Name is required.")]
            public string Name { get; set; } = string.Empty;

            public Guid? ParentSectorId { get; set; }
        }
    }
}
