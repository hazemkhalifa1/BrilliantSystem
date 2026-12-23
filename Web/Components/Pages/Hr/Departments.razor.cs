using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;

namespace BrilliantSystem.Web.Components.Pages.Hr
{
    public partial class Departments
    {

        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;
        public StatusBar status = default!;
        public ConfirmDialog confirm = default!;

        private List<DepartmentDto> items = new();
        private bool loading = true;
        private DepartmentForm? editing;
        private bool isEdit;
        private Guid? managerId;

        private List<EmployeeNameDto> employeesNames = new();

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;
            await Load();
        }

        private async Task Load()
        {
            loading = true;
            try
            {
                var result = await Api.GetAllAsync(pageSize: 200);
                items = result?.Items ?? new();
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { loading = false; StateHasChanged(); }
        }

        private async Task OpenCreate()
        {
            if (!CanCreate) return;
            isEdit = false;
            editing = new DepartmentForm();
            employeesNames = new();
            managerId = null;
        }

        private void CloseEditor() => editing = null;

        private async Task OpenEdit(DepartmentDto d)
        {
            if (!CanUpdate) return;
            isEdit = true;
            editing = new DepartmentForm { Id = d.Id, Name = d.Name };
            managerId = d.ManagerId;

            try
            {
                employeesNames = await EmployeeApi.GetNamesAsync() ?? new();
            }
            catch { employeesNames = new(); }

            StateHasChanged();
        }

        private async Task Save()
        {
            if (editing is null) return;
            try
            {
                if (isEdit) await Api.UpdateAsync(editing.Id, editing.Name, managerId);
                else await Api.CreateAsync(editing.Name, managerId);
                status.Success(isEdit ? "Department updated." : "Department created.");
                editing = null;
                await Load();
            }
            catch (ApiException ex) { status.Error(ex.Message); }
        }

        private Task AskDelete(DepartmentDto d)
        {
            if (!CanDelete) return Task.CompletedTask;
            return InvokeAsync(() => confirm.Show("DELETE DEPARTMENT", $"Delete department '{d.Name}'?", async () =>
            {
                try { await Api.DeleteAsync(d.Id); status.Success("Department deleted."); await Load(); }
                catch (ApiException ex) { status.Error(ex.Message); }
            }));
        }

        private void ClearManager() => managerId = null;

        private static Guid EmployeeId(EmployeeNameDto e) => e.Id;
        private static string EmployeeName(EmployeeNameDto e) => e.Name;

        private sealed class DepartmentForm
        {
            public Guid Id { get; set; }
            [System.ComponentModel.DataAnnotations.Required(ErrorMessage = "Name is required.")]
            public string Name { get; set; } = string.Empty;
        }

        private bool CanView => Easy("Hr.Departments.View");
        private bool CanCreate => Easy("Hr.Departments.Create");
        private bool CanUpdate => Easy("Hr.Departments.Update");
        private bool CanDelete => Easy("Hr.Departments.Delete");
        private bool Easy(string p) => AuthState.CurrentUser?.HasClaim("permission", p) ?? false;
    }
}
