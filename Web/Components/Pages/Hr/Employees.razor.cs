using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.JSInterop;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace BrilliantSystem.Web.Components.Pages.Hr
{
    public partial class Employees
    {

        [Parameter] public string Type { get; set; }
        [Inject] private NavigationManager Nav { get; set; } = default!;
        [Inject] private EmployeesListState ListState { get; set; } = default!;
        [Inject] private IJSRuntime JS { get; set; } = default!;

        public StatusBar status = default!;
        public ConfirmDialog confirm = default!;

        private List<EmployeeDto> items = new();
        private List<DepartmentNameDto> deptOptions = new();
        private List<HiringDocTypeNameDto> docTypeOptions = new();
        private List<ShiftName> shiftOptions = new();
        private bool loading = true;
        private string search = string.Empty;
        private int page = 1;
        private int? intType = null;
        private bool _initialized;
        private string? _loadedType;
        private bool hasNext;
        private int totalCount;
        private int totalPages;
        private int pageSize = 50;
        private string toDateStr = DefaultTo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        private string fromDateStr = DefaultFrom.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        private string statusFilter = "Active";
        private string departmentFilter = string.Empty;
        private bool? docStatusFilter = null;

        private string sortBy = "name";
        private bool sortDescending;

        private static DateTime DefaultTo => new(DateTime.Now.Year, DateTime.Now.Month, 25);
        private static DateTime DefaultFrom => DefaultTo.AddMonths(-1).AddDays(1);

        private static readonly (string Value, string LabelKey, string DotClass)[] StatusOptions =
        [
            ("", "common.all", "hxp-status-dot--all"),
        ("Active", "employees.active", "hxp-status-dot--0"),
        ("Inactive", "employees.inactive", "hxp-status-dot--1"),
        ("Terminated", "employees.terminated", "hxp-status-dot--2")
        ];
        private static readonly (bool? Value, string LabelKey, string DotClass)[] DocStatusOptions =
        [
            (null, "common.all", "hxp-status-dot--all"),
        (true, "employeeDetails.docsCompleted", "hxp-status-dot--0"),
        (false, "employeeDetails.docsIncomplete", "hxp-status-dot--2")
        ];

        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;

        public void Dispose()
        {
            Loc.OnLanguageChanged -= StateHasChanged;
            debounce?.Dispose();
        }

        protected override async Task OnParametersSetAsync()
        {
            if (ListState.HasState)
            {
                page = ListState.Page;
                search = ListState.Search;
                fromDateStr = ListState.FromDate;
                toDateStr = ListState.ToDate;
                statusFilter = ListState.Status;
                departmentFilter = ListState.DepartmentId;
                docStatusFilter = ListState.DocStatus;
                sortBy = ListState.SortBy;
                sortDescending = ListState.SortDescending;
                ListState.HasState = false;
            }

            if (_initialized && !string.Equals(_loadedType, Type, StringComparison.OrdinalIgnoreCase))
            {
                _loadedType = Type;
                page = 1;
                editing = null;
                formError = null;
                items.Clear();
                totalCount = 0;
                await Load();
            }
        }

        private int FirstRow => totalCount == 0 ? 0 : (page - 1) * pageSize + 1;
        private int LastRow => Math.Min(page * pageSize, totalCount);

        private bool HasActiveFilters =>
            !string.IsNullOrWhiteSpace(search) ||
            !string.IsNullOrWhiteSpace(departmentFilter) ||
            fromDateStr != DefaultFrom.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ||
            toDateStr != DefaultTo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ||
            !string.IsNullOrWhiteSpace(statusFilter) ||
            docStatusFilter.HasValue;

        private Guid? SelectedDepartmentId =>
            Guid.TryParse(departmentFilter, out var id) && id != Guid.Empty ? id : null;

        private async Task Load()
        {
            loading = true;
            try
            {
                intType = string.Equals(Type, "Employee", StringComparison.OrdinalIgnoreCase) ? null : string.Equals(Type, "Projects", StringComparison.OrdinalIgnoreCase) ? 2 : 0;
                DateOnly? to = ParseDate(toDateStr);
                DateOnly? from = ParseDate(fromDateStr);
                var paged = await Api.GetAllAsync(intType, search, page, pageSize, from, to, statusFilter, SelectedDepartmentId, sortBy: sortBy,
                    sortDescending: sortDescending, documentStatus: docStatusFilter);
                items = paged?.Items ?? new();
                hasNext = paged?.HasNext ?? false;
                totalCount = paged?.TotalCount ?? items.Count;
                totalPages = paged?.TotalPages ?? (totalCount == 0 ? 1 : (int)Math.Ceiling(totalCount / (double)pageSize));
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { loading = false; StateHasChanged(); }
        }

        private async Task SelectStatusAsync(string value)
        {
            if (statusFilter == value) return;
            statusFilter = value;
            page = 1;
            await Load();
        }

        private async Task OnDocStatusChange(bool? value)
        {
            if (docStatusFilter == value) return;
            docStatusFilter = value;
            page = 1;
            await Load();
        }

        private void OnDepartmentChange(ChangeEventArgs ev)
        {
            departmentFilter = ev.Value?.ToString() ?? string.Empty;
            page = 1;
            _ = InvokeAsync(Load);
        }

        private void OnFromChange(ChangeEventArgs ev)
        {
            fromDateStr = ev.Value?.ToString() ?? string.Empty;
            page = 1;
            _ = InvokeAsync(Load);
        }

        private void OnToChange(ChangeEventArgs ev)
        {
            toDateStr = ev.Value?.ToString() ?? string.Empty;
            page = 1;
            _ = InvokeAsync(Load);
        }

        private void ClearFilters()
        {
            search = string.Empty;
            departmentFilter = string.Empty;
            toDateStr = DefaultTo.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            fromDateStr = DefaultFrom.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
            statusFilter = string.Empty;
            docStatusFilter = null;
            page = 1;
            _ = InvokeAsync(Load);
        }

        private static DateOnly? ParseDate(string value) =>
            DateOnly.TryParseExact(value, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d)
                ? d
                : DateOnly.TryParse(value, CultureInfo.InvariantCulture, out var fallback) ? fallback : null;

        private static string Initials(string name)
        {
            var parts = name.Split([' ', '-', '_'], StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
                return $"{char.ToUpperInvariant(parts[0][0])}{char.ToUpperInvariant(parts[1][0])}";
            var clean = name.Trim();
            if (clean.Length >= 2)
                return clean[..2].ToUpperInvariant();
            return clean.Length == 1 ? clean.ToUpperInvariant() : "EM";
        }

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


        private static string AvatarColorClass(string name)
        {
            var sum = 0;
            foreach (var ch in name) sum += ch;
            return $"cust-avatar--{(sum % 5) + 1}";
        }

        private string LevelLabel(string level) => level switch
        {
            "Junior" => Loc.T("employees.junior"),
            "Mid" => Loc.T("employees.mid"),
            "Senior" => Loc.T("employees.senior"),
            "Interior" => Loc.T("employees.interior"),
            _ => level.ToUpperInvariant()
        };

        private string StatusLabel(string s) => s switch
        {
            "Active" => Loc.T("employees.active"),
            "Inactive" => Loc.T("employees.inactive"),
            "Terminated" => Loc.T("employees.terminated"),
            _ => s.ToUpperInvariant()
        };

        private string DocStatusLabel(bool s)
        => s ? Loc.T("employeeDetails.docsCompleted") : Loc.T("employeeDetails.docsIncomplete");


        private static string StatusBadgeClass(string s) => s switch
        {
            "Active" => "badge--blue",
            "Inactive" => "badge--amber",
            _ => "badge--red"
        };

        private static string DocStatusBadgeClass(bool s)
            => s ? "badge--blue" : "badge--red";



        private EmployeeForm? editing;
        private bool isEdit;
        private string deptIdString = string.Empty;
        private string docTypeIdString = string.Empty;
        private string shiftIdString = string.Empty;
        private string? formError;

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;
            _initialized = true;
            _loadedType = Type;
            try
            {
                deptOptions = (await Departments.GetNamesAsync()) ?? new();
                docTypeOptions = (await DocTypes.GetNamesAsync()) ?? new();
                shiftOptions = (await Shifts.GetShiftNamesAsync()) ?? new();
            }
            catch { }
            await Load();
        }

        private void NavTo(EmployeeDto e)
        {
            SaveListState();
            Nav.NavigateTo($"hr/employees/{e.Id}");
        }

        private void SaveListState()
        {
            ListState.HasState = true;
            ListState.Page = page;
            ListState.Search = search;
            ListState.SortBy = sortBy;
            ListState.SortDescending = sortDescending;
            ListState.FromDate = fromDateStr;
            ListState.ToDate = toDateStr;
            ListState.Status = statusFilter;
            ListState.DepartmentId = departmentFilter;
            ListState.DocStatus = docStatusFilter;
        }

        private void OpenCreate()
        {
            isEdit = false;
            formError = null;
            editing = new EmployeeForm();
            deptIdString = string.Empty;
            docTypeIdString = string.Empty;
            shiftIdString = string.Empty;
        }

        private void CloseEditor() { editing = null; formError = null; }

        private void OpenEdit(EmployeeDto e)
        {
            isEdit = true;
            formError = null;
            editing = new EmployeeForm
            {
                Id = e.Id,
                Name = e.Name,
                EmployeeType = e.EmployeeType,
                TitleSpec = e.TitleSpec,
                Birthday = e.Birthday,
                CompanyPhoneNumber = e.CompanyPhoneNumber,
                PersonalPhoneNumber = e.PersonalPhoneNumber,
                EmployeeCode = e.EmployeeCode,
                Email = e.Email,
                Level = ParseLevel(e.Level),
                ContractType = ParseContract(e.ContractType),
                Status = ParseStatus(e.Status),
                Age = e.Age,
                IsDisability = e.IsDisability,
                Have30 = e.Have30,
                HiringDate = e.HiringDate,
                SocialInsurance = e.SocialInsurance,
                MedicalGovInsurance = e.MedicalGovInsurance,
                Salary = e.Salary,
                Imprest = e.Imprest
            };
            deptIdString = e.DepartmentId.ToString();
            docTypeIdString = e.HiringDocTypeId.ToString();
            shiftIdString = e.ShiftId.ToString();
        }

        private static int ParseLevel(string s) => s switch
        {
            "Mid" => 1,
            "Senior" => 2,
            "Interior" => 3,
            _ => 0
        };
        private static int ParseContract(string s) => s switch
        {
            "Remote" => 1,
            "PartTime" => 2,
            _ => 0
        };
        private static int ParseStatus(string s) => s switch
        {
            "Inactive" => 1,
            "Terminated" => 2,
            _ => 0
        };

        private async Task Save()
        {
            if (editing is null) return;
            formError = null;

            if (!Guid.TryParse(deptIdString, out var deptId)) { formError = Loc.T("employees.department") + " is required."; return; }
            if (!Guid.TryParse(docTypeIdString, out var dtId)) { formError = Loc.T("employees.hiringDocType") + " is required."; return; }
            if (!Guid.TryParse(shiftIdString, out var sId)) { formError = Loc.T("employees.shift") + " is required."; return; }
            if (editing.EmployeeCode == 0) { formError = Loc.T("employees.employeeCode") + " is required."; return; }

            var req = new EmployeeSaveRequest
            {
                Name = editing.Name,
                EmployeeType = editing.EmployeeType > 0 ? editing.EmployeeType : intType ?? 1,
                Email = editing.Email,
                CompanyPhoneNumber = editing.CompanyPhoneNumber,
                PersonalPhoneNumber = editing.PersonalPhoneNumber,
                TitleSpec = editing.TitleSpec,
                Level = editing.Level,
                EmployeeCode = editing.EmployeeCode.Value,
                Age = editing.Age,
                IsDisability = editing.IsDisability,
                Have30 = editing.Have30,
                Birthday = editing.Birthday,
                HiringDate = editing.HiringDate,
                ContractType = editing.ContractType,
                SocialInsurance = editing.SocialInsurance,
                MedicalGovInsurance = editing.MedicalGovInsurance,
                Status = editing.Status,
                Salary = editing.Salary,
                Imprest = editing.Imprest,
                DepartmentId = deptId,
                HiringDocTypeId = dtId,
                ShiftId = sId
            };

            try
            {
                if (isEdit) await Api.UpdateAsync(editing.Id, req);
                else await Api.CreateAsync(req);

                status.Success(isEdit ? Loc.T("employees.updated") : Loc.T("employees.created"));
                editing = null;
                await Load();
            }
            catch (ApiException ex) { formError = ex.Message; }
        }

        private Task AskDelete(EmployeeDto e) =>
            InvokeAsync(() => confirm.Show(Loc.T("employees.deleteTitle"), Loc.T("employees.deleteConfirm", e.Name), async () =>
            {
                try { await Api.DeleteAsync(e.Id); status.Success(Loc.T("employees.deleted")); await Load(); }
                catch (ApiException ex) { status.Error(ex.Message); }
            }));

        private async Task GoToPage(int p) { page = p; await Load(); }

        private async Task OnPageSizeSelect(ChangeEventArgs ev)
        {
            if (int.TryParse(ev.Value?.ToString(), out var size) && size > 0)
                await OnPageSizeChanged(size);
        }

        private bool exporting;
        private async Task ExportExcel()
        {
            if (exporting) return;
            exporting = true;
            StateHasChanged();
            try
            {
                DateOnly? from = ParseDate(fromDateStr);
                DateOnly? to = ParseDate(toDateStr);
                var bytes = await Api.ExportAttendanceAsync(
                    string.IsNullOrWhiteSpace(search) ? null : search,
                    intType,
                    from, to,
                    SelectedDepartmentId,
                    string.IsNullOrWhiteSpace(statusFilter) ? null : statusFilter,
                    docStatusFilter);
                var base64 = Convert.ToBase64String(bytes);
                var fileName = $"EmployeesLogs_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                await JS.InvokeVoidAsync("brilliant.downloadFile", fileName, base64, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            catch (Exception ex) { status.Error(ex.Message); }
            finally { exporting = false; StateHasChanged(); }
        }

        private async Task ExportInfoExcel()
        {
            if (exporting) return;
            exporting = true;
            StateHasChanged();
            try
            {
                DateOnly? from = ParseDate(fromDateStr);
                DateOnly? to = ParseDate(toDateStr);
                var bytes = await Api.ExportInfoAsync(
                    string.IsNullOrWhiteSpace(search) ? null : search,
                    from, to,
                    SelectedDepartmentId,
                    string.IsNullOrWhiteSpace(statusFilter) ? null : statusFilter,
                    docStatusFilter);
                var base64 = Convert.ToBase64String(bytes);
                var fileName = $"EmployeesInfo_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                await JS.InvokeVoidAsync("brilliant.downloadFile", fileName, base64, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            catch (Exception ex) { status.Error(ex.Message); }
            finally { exporting = false; StateHasChanged(); }
        }

        private bool exportingMissing;
        private async Task ExportMissingDocs()
        {
            if (exportingMissing) return;
            exportingMissing = true;
            StateHasChanged();
            try
            {
                var bytes = await Api.ExportMissingDocsAsync();
                var base64 = Convert.ToBase64String(bytes);
                var fileName = $"MissingDocs_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                await JS.InvokeVoidAsync("brilliant.downloadFile", fileName, base64, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            catch (Exception ex) { status.Error(ex.Message); }
            finally { exportingMissing = false; StateHasChanged(); }
        }

        private async Task OnPageSizeChanged(int size) { pageSize = size; page = 1; await Load(); }

        private Timer? debounce;
        private void OnSearchInput(ChangeEventArgs ev)
        {
            search = ev.Value?.ToString() ?? string.Empty;
            debounce?.Dispose();
            debounce = new Timer(async _ => { page = 1; await InvokeAsync(Load); }, null, 400, Timeout.Infinite);
        }

        private sealed class EmployeeForm
        {
            public Guid Id { get; set; }
            [Required(ErrorMessage = "Name is required.")]
            public string Name { get; set; } = string.Empty;
            [Required(ErrorMessage = "Employee code is required.")]
            public int? EmployeeCode { get; set; }
            [EmailAddress(ErrorMessage = "Enter a valid email.")]
            public string Email { get; set; } = string.Empty;
            public string CompanyPhoneNumber { get; set; } = string.Empty;
            public string PersonalPhoneNumber { get; set; } = string.Empty;
            public string TitleSpec { get; set; } = string.Empty;
            public int Level { get; set; }
            public int EmployeeType { get; set; } = 1;
            public int Age { get; set; }
            public bool IsDisability { get; set; }
            public DateTime HiringDate { get; set; } = DateTime.Today;
            public DateTime Birthday { get; set; } = DateTime.Today;
            public bool Have30 { get; set; }
            public int ContractType { get; set; }
            public bool SocialInsurance { get; set; }
            public bool MedicalGovInsurance { get; set; }
            public int Status { get; set; }
            public decimal Salary { get; set; }
            public decimal Imprest { get; set; }
        }

        private bool IsProjects => string.Equals(Type, "Projects", StringComparison.OrdinalIgnoreCase) || string.Equals(Type, "Project", StringComparison.OrdinalIgnoreCase);
        private bool CanView => IsProjects ? (AdminOr("Projects.Employees.View") || Easy("Hr.Employees.View")) : Easy("Hr.Employees.View");
        private bool CanCreate => IsProjects ? (AdminOr("Projects.Employees.Create") || Easy("Hr.Employees.Create")) : Easy("Hr.Employees.Create");
        private bool CanUpdate => IsProjects ? (AdminOr("Projects.Employees.Update") || Easy("Hr.Employees.Update")) : Easy("Hr.Employees.Update");
        private bool CanDelete => IsProjects ? (AdminOr("Projects.Employees.Delete") || Easy("Hr.Employees.Delete")) : Easy("Hr.Employees.Delete");
        private bool CanViewSalary => AdminOr("Hr.Salaries.View");
        private bool CanAddSalary => AdminOr("Hr.Salaries.Create");
        private bool CanEditSalary => AdminOr("Hr.Salaries.Update");
        private bool Easy(string p) => AdminOr(p);
        private bool AdminOr(string p) => AuthState.CurrentUser?.IsInRole("Admin") == true || AuthState.CurrentUser?.HasClaim("permission", p) == true;

    }
}
