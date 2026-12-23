using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Features.Employee;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;
using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace BrilliantSystem.Web.Components.Pages.Hr
{
    public partial class EmployeeDetails
    {
        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;

        [Parameter] public Guid Id { get; set; }

        public StatusBar status = default!;
        public ConfirmDialog confirm = default!;

        private EmployeeForm? editing;

        private bool isEdit = true;
        private string? formError;
        private string deptIdString = string.Empty;
        private string docTypeIdString = string.Empty;
        private string shiftIdString = string.Empty;
        private DateOnly? fromDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-30));
        private DateOnly? toDate = DateOnly.FromDateTime(DateTime.Today);
        private string? fromDateStr => fromDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        private string? toDateStr => toDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        private List<DepartmentNameDto> deptOptions = new();
        private List<HiringDocTypeNameDto> docTypeOptions = new();
        private List<ShiftName> shiftOptions = new();

        private void OpenEdit()
        {
            if (!CanUpdate || employee is null) return;
            isEdit = true;
            formError = null;
            editing = new EmployeeForm
            {
                Id = employee.Id,
                Name = employee.Name,
                TitleSpec = employee.TitleSpec,
                CompanyPhoneNumber = employee.CompanyPhoneNumber,
                PersonalPhoneNumber = employee.PersonalPhoneNumber,
                EmployeeCode = employee.EmployeeCode,
                EmployeeType = employee.EmployeeType,
                Email = employee.Email,
                Level = ParseLevel(employee.Level),
                ContractType = ParseContract(employee.ContractType),
                Status = ParseStatus(employee.Status),
                Age = employee.Age,
                IsDisability = employee.IsDisability,
                HiringDate = employee.HiringDate,
                Birthday = employee.Birthday,
                SocialInsurance = employee.SocialInsurance,
                MedicalGovInsurance = employee.MedicalGovInsurance,
                Have30 = employee.Have30,
                Salary = employee.Salary,
                Imprest = employee.Imprest
            };
            deptIdString = employee.DepartmentId.ToString();
            docTypeIdString = employee.HiringDocTypeId.ToString();
            shiftIdString = employee.ShiftId.ToString();
        }

        private void CloseEditor() { editing = null; formError = null; }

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
            if (string.IsNullOrWhiteSpace(editing.Email)) { formError = Loc.T("employees.email") + " is required."; return; }

            var req = new EmployeeSaveRequest
            {
                Name = editing.Name,
                Email = editing.Email,
                CompanyPhoneNumber = editing.CompanyPhoneNumber,
                PersonalPhoneNumber = editing.PersonalPhoneNumber,
                TitleSpec = editing.TitleSpec,
                Level = editing.Level,
                EmployeeType = editing.EmployeeType,
                EmployeeCode = editing.EmployeeCode,
                Age = editing.Age,
                IsDisability = editing.IsDisability,
                Birthday = editing.Birthday,
                HiringDate = editing.HiringDate,
                ContractType = editing.ContractType,
                SocialInsurance = editing.SocialInsurance,
                Have30 = editing.Have30,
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
                await Api.UpdateAsync(editing.Id, req);
                status.Success("Employee updated.");
                editing = null; formError = null;
                await ReloadEmployeeAsync();
            }
            catch (ApiException ex) { formError = ex.Message; }
        }

        private sealed class EmployeeForm
        {
            public Guid Id { get; set; }
            [Required(ErrorMessage = "Name is required.")]
            public string Name { get; set; } = string.Empty;
            [Required(ErrorMessage = "Employee code is required.")]
            public int EmployeeCode { get; set; }
            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress(ErrorMessage = "Enter a valid email.")]
            public string Email { get; set; } = string.Empty;
            public string CompanyPhoneNumber { get; set; } = string.Empty;
            public string PersonalPhoneNumber { get; set; } = string.Empty;
            public string TitleSpec { get; set; } = string.Empty;
            public int Level { get; set; }
            public int EmployeeType { get; set; }
            public int Age { get; set; }
            public bool IsDisability { get; set; }
            public DateTime HiringDate { get; set; } = DateTime.Today;
            public DateTime Birthday { get; set; } = DateTime.Today;
            public int ContractType { get; set; }
            public bool SocialInsurance { get; set; }
            public bool Have30 { get; set; }
            public bool MedicalGovInsurance { get; set; }
            public int Status { get; set; }
            public decimal Salary { get; set; }
            public decimal Imprest { get; set; }
        }

        private EmployeeProfileDto? employee;
        private List<LeaveRecordDto> leaves = new();
        private List<ExitPermitDto> permits = new();
        private bool permitLoading;
        private bool loading = true;
        private int MonthOfService => employee is null ? 0 : Math.Max(0, (int)((DateTime.UtcNow - employee.HiringDate).TotalDays / 30));
        private int YearsOfService => employee is null ? 0 : Math.Max(0, MonthOfService / 12);

        private HiringDocTypeDto? docType;
        private List<HiringDocItem> requiredDocs => docType?.HiringDocDtos ?? new();
        private List<EmployeeHiringDocDto> uploadedDocs = new();
        // Docs completion for the top status card: a doc is settled when it has a
        // record — an uploaded file OR a "not needed" marker.
        private int docsOnFile => uploadedDocs.Count(e => requiredDocs.Any(d => d.Id == e.HiringDocId));
        private bool docLoading;
        private Guid? uploading;
        private Guid? deleting;
        private Guid? noNeedSetting;
        private Guid? requiring;
        private Guid? previewing;
        private Dictionary<Guid, string> docNotes = new();

        private string GetDocNotes(Guid docId, EmployeeHiringDocDto? up = null)
            => docNotes.TryGetValue(docId, out var v) ? v : (up?.Notes ?? string.Empty);

        private async Task OnDocNotesChange(Guid docId, EmployeeHiringDocDto? up, ChangeEventArgs ev)
            => await PersistDocNotes(docId, up, ev.Value?.ToString() ?? string.Empty);


        private async Task PersistDocNotes(Guid docId, EmployeeHiringDocDto? up, string value)
        {
            docNotes[docId] = value;
            if (up is null || value == up.Notes) return;
            try
            {
                var res = await EmpDocs.UpdateNotesAsync(up.Id, value);
                if (res is not null) up.Notes = res.Notes;
                docNotes.Remove(docId);
                status.Success(Loc.T("employeeDetails.notesSaved"));
            }
            catch (ApiException ex) { status.Error(ex.Message); }
        }

        private void SetDocNotes(Guid docId, ChangeEventArgs ev)
            => docNotes[docId] = ev.Value?.ToString() ?? string.Empty;

        private sealed record EmpFileGroup(string Field, string LabelKey, List<string> Paths);

        private List<EmpFileGroup> FileGroups => employee is null ? new() : new()
    {
        new("custodies", "employeeDetails.filesCustodies", employee.EmployeeCustodies ?? new()),
        new("permissions", "employeeDetails.filesPermissions", employee.EmployeePermissions ?? new()),
        new("warning", "employeeDetails.filesWarning", employee.EmployeeWarning ?? new())
    };

        private string? uploadingFileField;
        private string? deletingFile;
        private string? previewingFile;

        private string? EmpFilePath(string field, int index)
        {
            var list = field switch
            {
                "custodies" => employee?.EmployeeCustodies,
                "permissions" => employee?.EmployeePermissions,
                "warning" => employee?.EmployeeWarning,
                _ => null
            };
            return list is not null && index >= 0 && index < list.Count ? list[index] : null;
        }

        private async Task OnEmpFileSelected(InputFileChangeEventArgs e, string field)
        {
            if (!CanUploadEmpFile || employee is null) return;
            var files = e.GetMultipleFiles(10);
            if (files.Count == 0) return;
            uploadingFileField = field;
            StateHasChanged();
            try
            {
                foreach (var file in files)
                {
                    await Api.UploadFileAsync(employee.Id, field, file);
                }
                status.Success(Loc.T("employeeDetails.filesUploaded"));
                await ReloadEmployeeAsync();
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { uploadingFileField = null; StateHasChanged(); }
        }

        private Task AskDeleteEmpFile(string field, int index)
        {
            if (!CanDeleteEmpFile || employee is null) return Task.CompletedTask;
            var name = FileNameOf(EmpFilePath(field, index) ?? string.Empty);
            return InvokeAsync(() => confirm.Show(
                Loc.T("employeeDetails.deleteFileTitle"),
                Loc.T("employeeDetails.deleteFileConfirm", name),
                async () =>
                {
                    deletingFile = $"{field}:{index}";
                    StateHasChanged();
                    try
                    {
                        await Api.DeleteFileAsync(employee.Id, field, index);
                        status.Success(Loc.T("employeeDetails.fileDeleted"));
                        await ReloadEmployeeAsync();
                    }
                    catch (ApiException ex) { status.Error(ex.Message); }
                    finally { deletingFile = null; StateHasChanged(); }
                }));
        }

        private async Task PreviewEmpFile(string field, int index, string labelKey)
        {
            if (employee is null) return;
            var path = EmpFilePath(field, index);
            if (path is null) return;
            previewingFile = $"{field}:{index}";
            StateHasChanged();
            try
            {
                var bytes = await Api.GetFileAsync(employee.Id, field, index);
                await Preview.OpenBytesAsync($"{Loc.T(labelKey)} // {FileNameOf(path)}", bytes, path);
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { previewingFile = null; StateHasChanged(); }
        }

        private List<DailyAttendanceDto> dailyItems = new();
        private bool dailyLoading;
        private int dailyPage = 1;
        private int dailyPageSize = 10;
        private int dailyTotal;
        private int dailyTotalPages;


        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;
            try { employee = await Api.GetByIdAsync(Id); }
            catch (ApiException ex) { status.Error(ex.Message); }

            try
            {
                deptOptions = (await Departments.GetNamesAsync()) ?? new();
                docTypeOptions = (await DocTypes.GetNamesAsync()) ?? new();
                shiftOptions = (await Shifts.GetShiftNamesAsync()) ?? new();
            }
            catch { }

            try
            {
                var all = await Leaves.GetAllAsync(search: employee?.Id.ToString(), pageSize: 500);
                leaves = all?.Items.ToList() ?? new();
                await LoadDailyAsync();
            }
            catch { }

            if (employee is not null) await LoadDocsAsync();
            if (employee is not null) await LoadRenewalsAsync();
            if (employee is not null) await LoadPermitsAsync();

            loading = false;
            StateHasChanged();
        }

        private async Task LoadDocsAsync()
        {
            docLoading = true;
            try
            {
                if (employee!.HiringDocTypeId != Guid.Empty)
                    docType = await DocTypes.GetByIdAsync(employee.HiringDocTypeId);
                uploadedDocs = (await EmpDocs.GetAllAsync(employee.Id))?.Items ?? new();
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { docLoading = false; StateHasChanged(); }
        }

        private List<ContractRenewDto> renewals = new();
        private bool renewLoading;
        private RenewForm? renewEditing;
        private IBrowserFile? renewFile;
        private bool renewSaving;
        private string? renewError;
        private Guid? renewDeleting;
        private Guid? renewPreviewing;
        private string? renewDateStr => renewEditing?.RenewDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        private sealed class RenewForm
        {
            public Guid Id { get; set; }
            public DateOnly RenewDate { get; set; }
            public string ExistingFilePath { get; set; } = string.Empty;
        }

        private async Task LoadRenewalsAsync()
        {
            if (employee is null) return;
            renewLoading = true;
            try
            {
                renewals = (await Renews.GetByEmployeeAsync(employee.Id))?.Items ?? new();
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { renewLoading = false; StateHasChanged(); }
        }

        private async Task LoadPermitsAsync()
        {
            if (employee is null || !CanViewPermits) return;
            permitLoading = true;
            try
            {
                permits = (await Permits.GetAllAsync(employeeId: employee.Id, pageSize: 500))?.Items.ToList() ?? new();
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { permitLoading = false; StateHasChanged(); }
        }

        private void OpenRenewEditor()
        {
            if (!CanCreate || employee is null) return;
            renewError = null;
            renewFile = null;
            renewEditing = new RenewForm
            {
                RenewDate = employee.RenewContractDate
                    ?? (employee.HiringDate == default
                        ? DateOnly.FromDateTime(DateTime.Today)
                        : DateOnly.FromDateTime(employee.HiringDate.AddYears(YearsOfService)))
            };
        }

        private void EditRenewal(ContractRenewDto renew)
        {
            if (!CanUpdate) return;
            renewError = null;
            renewFile = null;
            renewEditing = new RenewForm
            {
                Id = renew.Id,
                RenewDate = renew.RenewDate,
                ExistingFilePath = renew.RenewContractFilePath
            };
        }

        private void CloseRenewEditor()
        {
            if (renewSaving) return;
            renewEditing = null;
            renewFile = null;
            renewError = null;
        }

        private void OnRenewDateChange(ChangeEventArgs ev)
        {
            if (renewEditing is null) return;
            if (DateOnly.TryParse(ev.Value?.ToString(), CultureInfo.InvariantCulture, out var d))
                renewEditing.RenewDate = d;
        }

        private void OnRenewFileSelected(InputFileChangeEventArgs e)
        {
            renewFile = e.File;
            renewError = null;
        }

        private async Task SaveRenew()
        {
            if (renewEditing is null || employee is null || renewSaving) return;
            renewError = null;

            if (renewEditing.RenewDate == default)
            {
                renewError = Loc.T("employeeDetails.renewDateRequired");
                return;
            }

            renewSaving = true;
            StateHasChanged();
            try
            {
                if (renewEditing.Id == Guid.Empty)
                    await Renews.CreateAsync(employee.Id, renewEditing.RenewDate, renewFile);
                else
                    await Renews.UpdateAsync(renewEditing.Id, employee.Id, renewEditing.RenewDate, renewFile);

                status.Success(Loc.T("employeeDetails.renewSaved"));
                renewEditing = null;
                renewFile = null;
                await LoadRenewalsAsync();
                await ReloadEmployeeAsync();
            }
            catch (ApiException ex) { renewError = ex.Message; }
            catch (Exception ex) { renewError = ex.Message; }
            finally { renewSaving = false; StateHasChanged(); }
        }

        private Task AskDeleteRenewal(ContractRenewDto renew)
        {
            if (!CanDelete) return Task.CompletedTask;
            return InvokeAsync(() => confirm.Show(
                Loc.T("employeeDetails.renewDeleteTitle"),
                Loc.T("employeeDetails.renewDeleteConfirm", renew.RenewDate.ToString("yyyy-MM-dd")),
                async () =>
                {
                    renewDeleting = renew.Id;
                    StateHasChanged();
                    try
                    {
                        await Renews.DeleteAsync(renew.Id);
                        status.Success(Loc.T("employeeDetails.renewDeleted"));
                        await LoadRenewalsAsync();
                    }
                    catch (ApiException ex) { status.Error(ex.Message); }
                    finally { renewDeleting = null; StateHasChanged(); }
                }));
        }

        private async Task PreviewRenewal(ContractRenewDto renew)
        {
            renewPreviewing = renew.Id;
            StateHasChanged();
            try
            {
                var bytes = await Renews.GetFileAsync(renew.Id);
                await Preview.OpenBytesAsync($"{Loc.T("employeeDetails.renewFile")} // {FileNameOf(renew.RenewContractFilePath)}", bytes, renew.RenewContractFilePath);
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { renewPreviewing = null; StateHasChanged(); }
        }

        private async Task LoadDailyAsync()
        {
            if (employee is null) return;
            dailyLoading = true;
            try
            {
                var result = await Attendance.GetDailyAsync(
                    employeeCode: employee.EmployeeCode,
                    fromDate: fromDate,
                    toDate: toDate,
                    page: dailyPage,
                    pageSize: dailyPageSize);
                dailyItems = result?.Items ?? new();
                dailyTotal = result?.TotalCount ?? 0;
                dailyTotalPages = result?.TotalPages ?? 0;
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { dailyLoading = false; StateHasChanged(); }
        }

        private async Task ApplyDailyFilter()
        {
            dailyPage = 1;
            await ReloadEmployeeAsync();
            await LoadDailyAsync();
        }

        private async Task ReloadEmployeeAsync()
        {
            if (!CanView) return;
            try
            {
                employee = await Api.GetByIdAsync(Id, fromDate, toDate);
            }
            catch (ApiException ex) { status.Error(ex.Message); }
        }

        private async Task OnDailyPageChanged(int p)
        {
            dailyPage = p;
            await LoadDailyAsync();
        }

        private async Task OnPageSizeChanged(int size)
        {
            dailyPageSize = size;
            dailyPage = 1;
            await LoadDailyAsync();
        }

        private async Task OnDailyFromChange(ChangeEventArgs ev)
        {
            var val = ev.Value?.ToString();
            fromDate = DateOnly.TryParse(val, CultureInfo.InvariantCulture, out var d) ? d : null;
            await ApplyDailyFilter();
        }

        private async Task OnDailyToChange(ChangeEventArgs ev)
        {
            var val = ev.Value?.ToString();
            toDate = DateOnly.TryParse(val, CultureInfo.InvariantCulture, out var d) ? d : null;
            await ApplyDailyFilter();
        }

        private async Task ClearDailyFilters()
        {
            fromDate = null;
            toDate = null;
            await ApplyDailyFilter();
        }

        private async Task OnDocFileSelected(InputFileChangeEventArgs e, Guid hiringDocId)
        {
            var file = e.File;
            if (file is null) return;
            uploading = hiringDocId;
            StateHasChanged();
            try
            {
                var existing = uploadedDocs.FirstOrDefault(u => u.HiringDocId == hiringDocId);
                docNotes.TryGetValue(hiringDocId, out var notes);
                EmployeeHiringDocDto? res;
                if (existing is not null)
                {
                    res = await EmpDocs.UpdateAsync(existing.Id, employee!.Id, hiringDocId, file, notes);
                    status.Success(res is null ? "Document updated." : $"Updated: {res.HiringDocName}");
                }
                else
                {
                    res = await EmpDocs.UploadAsync(employee!.Id, hiringDocId, file, notes);
                    status.Success(res is null ? "Document uploaded." : $"Uploaded: {res.HiringDocName}");
                }
                docNotes.Remove(hiringDocId);
                await LoadDocsAsync();
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { uploading = null; StateHasChanged(); }
        }

        private Task AskDeleteDoc(EmployeeHiringDocDto up)
        {
            if (!CanDeleteDoc || employee is null) return Task.CompletedTask;
            return InvokeAsync(() => confirm.Show(
                Loc.T("employeeDetails.deleteFileTitle"),
                Loc.T("employeeDetails.deleteFileConfirm", up.HiringDocName),
                async () =>
                {
                    deleting = up.Id;
                    StateHasChanged();
                    try
                    {
                        await EmpDocs.DeleteAsync(up.Id);
                        status.Success(Loc.T("employeeDetails.fileDeleted"));
                        await LoadDocsAsync();
                    }
                    catch (ApiException ex) { status.Error(ex.Message); }
                    finally { deleting = null; StateHasChanged(); }
                }));
        }

        private Task AskNoNeed(HiringDocItem doc)
        {
            if (!CanUploadDoc || employee is null) return Task.CompletedTask;
            return InvokeAsync(() => confirm.Show(
                Loc.T("employeeDetails.noNeedTitle"),
                Loc.T("employeeDetails.noNeedConfirm", doc.Name),
                async () =>
                {
                    noNeedSetting = doc.Id;
                    StateHasChanged();
                    try
                    {
                        await EmpDocs.MarkNoNeedAsync(employee.Id, doc.Id, GetDocNotes(doc.Id));
                        docNotes.Remove(doc.Id);
                        status.Success(Loc.T("employeeDetails.noNeedSet"));
                        await OnAfterRenderAsync(true);
                    }
                    catch (ApiException ex) { status.Error(ex.Message); }
                    finally { noNeedSetting = null; StateHasChanged(); }
                }));
        }

        private Task AskRequire(EmployeeHiringDocDto up)
        {
            if (!CanUploadDoc || employee is null) return Task.CompletedTask;
            return InvokeAsync(() => confirm.Show(
                Loc.T("employeeDetails.toNeedTitle"),
                Loc.T("employeeDetails.toNeedConfirm", up.HiringDocName),
                async () =>
                {
                    requiring = up.Id;
                    StateHasChanged();
                    try
                    {
                        await EmpDocs.MarkRequiredAsync(up.Id);
                        status.Success(Loc.T("employeeDetails.toNeedSet"));
                        await LoadDocsAsync();
                    }
                    catch (ApiException ex) { status.Error(ex.Message); }
                    finally { requiring = null; StateHasChanged(); }
                }));
        }

        private static string FileNameOf(string path)
        {
            var name = string.IsNullOrEmpty(path) ? "-" : path[(path.LastIndexOf('\\') + 1)..];
            // Physical names are stored as "guid-original.pdf" — show the readable part.
            if (name.Length > 37 && Guid.TryParse(name[..36], out _)) name = name[37..];
            return name;
        }

        private async Task PreviewDoc(EmployeeHiringDocDto up)
        {
            previewing = up.Id;
            StateHasChanged();
            try
            {
                var bytes = await EmpDocs.GetFileAsync(up.Id);
                await Preview.OpenBytesAsync($"{up.HiringDocName} // {FileNameOf(up.FilePath)}", bytes, up.FilePath);
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            finally { previewing = null; StateHasChanged(); }
        }

        private void Back() => Nav.NavigateTo("/hr/employees/" + (employee?.EmployeeType == 2 ? "Projects" : "Employee"));
        private bool showExportFilter;
        private bool exportingDetails;
        private DateOnly? exportFromDate;
        private DateOnly? exportToDate;
        private string? exportFromDateStr => exportFromDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        private string? exportToDateStr => exportToDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

        private void OpenExportFilter()
        {
            if (employee is null) return;
            exportFromDate = fromDate ?? DateOnly.FromDateTime(DateTime.Today.AddDays(-30));
            showExportFilter = true;
        }

        private void CloseExportFilter()
        {
            if (exportingDetails) return;
            showExportFilter = false;
        }

        private void OnExportFromChange(ChangeEventArgs args)
        {
            var val = args?.Value?.ToString();
            exportFromDate = DateOnly.TryParse(val, CultureInfo.InvariantCulture, out var d) ? d : null;
        }

        private void OnExportToChange(ChangeEventArgs args)
        {
            var val = args?.Value?.ToString();
            exportToDate = DateOnly.TryParse(val, CultureInfo.InvariantCulture, out var d) ? d : null;
        }

        private async Task ConfirmExport()
        {
            if (exportingDetails || employee is null) return;
            exportingDetails = true;
            StateHasChanged();
            try
            {
                var bytes = await Api.ExportDetailsAsync(Id, exportFromDate, exportToDate);
                var base64 = Convert.ToBase64String(bytes);
                var fileName = $"{employee.Name}_Details_{employee.EmployeeCode}_{DateTime.Now:yyyyMMddHHmmss}.xlsx";
                await JS.InvokeVoidAsync("brilliant.downloadFile", fileName, base64,
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");
                showExportFilter = false;
            }
            catch (ApiException ex) { status.Error(ex.Message); }
            catch (Exception ex) { status.Error(ex.Message); }
            finally { exportingDetails = false; StateHasChanged(); }
        }

        [Inject] private NavigationManager Nav { get; set; } = default!;
        [Inject] private IJSRuntime JS { get; set; } = default!;

        private bool IsProjects => employee?.EmployeeType == 2;
        private bool CanView => employee is null
            ? (AdminOr("Hr.Employees.View") || AdminOr("Projects.Employees.View"))
            : (IsProjects ? (AdminOr("Projects.Employees.View") || AdminOr("Hr.Employees.View")) : AdminOr("Hr.Employees.View"));
        private bool CanViewPermits => IsProjects ? (AdminOr("Projects.ExitPermits.View") || AdminOr("Hr.ExitPermits.View")) : AdminOr("Hr.ExitPermits.View");
        private bool CanUpdate => IsProjects ? (AdminOr("Projects.Employees.Update") || AdminOr("Hr.Employees.Update")) : AdminOr("Hr.Employees.Update");
        private bool CanCreate => IsProjects ? (AdminOr("Projects.Employees.Create") || AdminOr("Hr.Employees.Create")) : AdminOr("Hr.Employees.Create");
        private bool CanDelete => IsProjects ? (AdminOr("Projects.Employees.Delete") || AdminOr("Hr.Employees.Delete")) : AdminOr("Hr.Employees.Delete");
        private bool CanViewSalary => AdminOr("Hr.Salaries.View");
        private bool CanEditSalary => AdminOr("Hr.Salaries.Update");
        private bool CanAddSalary => AdminOr("Hr.Salaries.Create");
        private bool CanUploadDoc => AdminOr("Hr.DocTypes.Create") || AdminOr("Hr.DocTypes.Update") || CanUpdate;
        private bool CanDeleteDoc => AdminOr("Hr.DocTypes.Delete") || CanDelete;
        private bool CanUploadEmpFile => CanUpdate;
        private bool CanDeleteEmpFile => CanUpdate;
        private bool AdminOr(string p) => AuthState.CurrentUser.Has(p);

    }
}
