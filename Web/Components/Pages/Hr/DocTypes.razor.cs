using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;

namespace BrilliantSystem.Web.Components.Pages.Hr
{
    public partial class DocTypes
    {

        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;
        public StatusBar status = default!;
        public ConfirmDialog confirm = default!;

        private List<HiringDocTypeDto> items = new();
        private bool loading = true;
        private Guid? expanded;

        private DocTypeForm? editing;
        private bool isEdit;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;
            await Load();
        }

        private void Toggle(Guid id) => expanded = expanded == id ? null : id;

        private async Task Load()
        {
            loading = true;
            try { items = (await Api.GetAllAsync(pageSize: 200))?.Items ?? new(); }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { loading = false; StateHasChanged(); }
        }

        private void OpenCreate() { if (!CanCreate) return; isEdit = false; editing = new DocTypeForm(); }

        private void CloseEditor() => editing = null;

        private void OpenEdit(HiringDocTypeDto t)
        {
            if (!CanUpdate) return;
            isEdit = true;
            editing = new DocTypeForm
            {
                Id = t.Id,
                Name = t.Name,
                Docs = t.HiringDocDtos.Select(d => new HiringDocItem { Id = d.Id, Name = d.Name }).ToList()
            };
        }

        private async Task Save()
        {
            if (editing is null) return;
            try
            {
                var req = new HiringDocTypeSaveRequest
                {
                    Name = editing.Name,
                    HiringDocDtos = editing.Docs.Where(d => !string.IsNullOrWhiteSpace(d.Name)).ToList()
                };
                if (isEdit) await Api.UpdateAsync(editing.Id, req);
                else await Api.CreateAsync(req);

                status.Success(isEdit ? "Doc type updated." : "Doc type created.");
                editing = null;
                await Load();
            }
            catch (ApiException ex) { status.Error(ex.Message); }
        }

        private Task AskDelete(HiringDocTypeDto t)
        {
            if (!CanDelete) return Task.CompletedTask;
            return InvokeAsync(() => confirm.Show("DELETE DOC TYPE", $"Delete '{t.Name}'? Employees referencing it will block deletion.", async () =>
            {
                try { await Api.DeleteAsync(t.Id); status.Success("Deleted."); await Load(); }
                catch (ApiException ex) { status.Error(ex.Message); }
            }));
        }

        private sealed class DocTypeForm
        {
            public Guid Id { get; set; }
            [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Name is required.")]
            public string Name { get; set; } = string.Empty;
            public List<HiringDocItem> Docs { get; set; } = new();
        }

        private bool CanView => Easy("Hr.DocTypes.View");
        private bool CanCreate => Easy("Hr.DocTypes.Create");
        private bool CanUpdate => Easy("Hr.DocTypes.Update");
        private bool CanDelete => Easy("Hr.DocTypes.Delete");
        private bool Easy(string p) => AuthState.CurrentUser?.HasClaim("permission", p) ?? false;
    }
}
