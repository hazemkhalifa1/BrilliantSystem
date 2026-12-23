using BrilliantSystem.Web.Components.Shared;
using BrilliantSystem.Web.Models;
using BrilliantSystem.Web.Services;
using Microsoft.AspNetCore.Components;

namespace BrilliantSystem.Web.Components.Pages.Hr
{
    public partial class TodayAttendance
    {
        [Parameter] public string Type { get; set; }
        private int? intType;
        private bool _initialized;
        private string? _loadedType;
        protected override void OnInitialized() => Loc.OnLanguageChanged += StateHasChanged;
        public StatusBar status = default!;
        private bool IsProjects => string.Equals(Type, "Projects", StringComparison.OrdinalIgnoreCase) || string.Equals(Type, "Project", StringComparison.OrdinalIgnoreCase);
        private bool CanView => IsProjects ? (Has("Projects.Attendance.View") || Has("Hr.Attendance.View")) : Has("Hr.Attendance.View");
        private bool Has(string permission) => AuthState.CurrentUser?.IsInRole("Admin") == true || (AuthState.CurrentUser?.HasClaim("permission", permission) ?? false);

        private static readonly (int Value, string Label)[] Reasons =
        {
        (0, "ANNUAL"), (1, "CASUAL"), (2, "SICK"), (3, "UNPAID"),
        (4, "HALF-UNPAID"), (5, "HALF-CASUAL"), (6, "HALF-ANNUAL"),
        (7, "MATERNITY"), (8, "MARRIAGE"), (9, "MORTALITY"),
        (10, "MILITARY"), (11, "HAJ"), (12, "REPLACEMENT DAY OFF")
    };

        private List<DailyAttendanceDto> todayItems = new();
        private List<DailyAttendanceDto> filteredItems = new();
        private bool loading = true;

        private int todayPage = 1;
        private int todayPageSize = 50;
        private string search = string.Empty;
        private bool HasActiveFilters => !string.IsNullOrWhiteSpace(search);
        private int todayCount;
        private int todayTotalPages;
        private DateOnly todayDate = DateOnly.FromDateTime(DateTime.Today);

        private DailyAttendanceDto? leaveFor;
        private LeaveForm leaveForm = new();

        private DailyAttendanceDto? editFor;
        private EditDailyForm editForm = new();

        protected override async Task OnParametersSetAsync()
        {
            if (_initialized && !string.Equals(_loadedType, Type, StringComparison.OrdinalIgnoreCase))
            {
                _loadedType = Type;
                todayPage = 1;
                leaveFor = null;
                editFor = null;
                todayItems.Clear();
                filteredItems.Clear();
                todayCount = 0;
                todayTotalPages = 0;
                await LoadTodayAsync();
            }
        }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (!firstRender) return;
            _initialized = true;
            _loadedType = Type;
            await LoadTodayAsync();
        }

        private async Task LoadTodayAsync()
        {
            loading = true;
            try
            {
                intType = string.Equals(Type, "Employee", StringComparison.OrdinalIgnoreCase) ? null : IsProjects ? 2 : null;
                var result = await Api.GetTodayAsync(page: todayPage, pageSize: todayPageSize, date: todayDate, employeeType: intType);
                todayItems = result?.Items ?? new();
                filteredItems = todayItems
                    .Where(d => (String.IsNullOrWhiteSpace(d.EmployeeName) || d.EmployeeName.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                                d.EmployeeCode == int.Parse(search))
                    .ToList();
                todayCount = result?.TotalCount ?? 0;
                todayTotalPages = result?.TotalPages ?? 0;
            }
            catch (ApiException ex)
            {
                status.Error(ex.Message);
            }
            finally
            {
                loading = false;
                StateHasChanged();
            }
        }

        private void OnSearchInput(ChangeEventArgs ev)
        {
            search = ev.Value?.ToString() ?? string.Empty;
            todayPage = 1;
            filteredItems = todayItems
                .Where(d => (String.IsNullOrWhiteSpace(d.EmployeeName) || d.EmployeeName.Contains(search, StringComparison.OrdinalIgnoreCase)) ||
                            d.EmployeeCode == int.Parse(search))
                .ToList();
        }

        private void ClearFilters()
        {
            search = string.Empty;
            todayPage = 1;
            filteredItems = todayItems.ToList();
        }

        private async Task OnDateChange(ChangeEventArgs ev)
        {
            var val = ev.Value?.ToString();
            if (DateOnly.TryParse(val, out var d))
            {
                todayDate = d;
                todayPage = 1;
                await LoadTodayAsync();
            }
        }

        private async Task GoTodayPage(int p)
        {
            todayPage = p;
            await LoadTodayAsync();
        }
        private void SyncToDate()
        {
            if (leaveForm is null) return;
            leaveForm.ToDate = ComputeToDate(leaveForm.Date, leaveForm.Days);
        }

        private static DateOnly ComputeToDate(DateOnly leaveDate, decimal days)
            => DateOnly.FromDateTime(leaveDate.ToDateTime(TimeOnly.MinValue).AddDays((double)(days - 1 > 0 ? days - 1 : 0)));

        private async Task OnPageSizeChanged(int size)
        {
            todayPageSize = size;
            todayPage = 1;
            await LoadTodayAsync();
        }

        private void OpenLeaveFor(DailyAttendanceDto log)
        {
            if (!CanCreateLeave) return;
            leaveFor = log;
            leaveForm = new LeaveForm();
            leaveForm.Date = todayDate;
            leaveForm.ToDate = todayDate;
            leaveForm.Reason = 0;
            leaveForm.Days = 1;
        }

        private void CloseLeave()
        {
            leaveFor = null;
            leaveForm = new LeaveForm();
        }

        private async Task SaveLeave()
        {
            if (leaveFor is null) return;
            try
            {
                var req = new LeaveSaveRequest
                {
                    EmployeeId = leaveFor.EmployeeId ?? Guid.Empty,
                    LeaveDate = leaveForm.Date,
                    ToDate = leaveForm.ToDate,
                    Reason = leaveForm.Reason,
                    Days = leaveForm.Days,
                    Notes = leaveForm.Notes
                };

                await LeaveApi.CreateAsync(req);
                status.Success($"Leave recorded for {leaveFor.EmployeeName}.");
                CloseLeave();
                await LoadTodayAsync();
            }
            catch (ApiException ex)
            {
                status.Error(ex.Message);
            }
        }

        private bool CanCreateLeave => Has("Hr.Leaves.Create") || Has("Hr.Leaves.View") || (IsProjects && (Has("Projects.Leaves.Create") || Has("Projects.Leaves.View")));

        private bool CanUpdateAttendance => Has("Hr.Attendance.Update") || (IsProjects && Has("Projects.Attendance.Update"));

        private void OpenEditFor(DailyAttendanceDto log)
        {
            if (!CanUpdateAttendance) return;
            editFor = log;
            editFor.TimeIn = log.TimeIn ?? TimeOnly.Parse("8:00:00");
            editFor.TimeOut = log.TimeOut ?? TimeOnly.Parse("17:00:00");
            editFor.Date = todayDate;
            editForm = new EditDailyForm
            {
                Status = log.Status,
                Notes = log.Notes ?? string.Empty,
                OverTime = Math.Round((decimal)log.TotalOverTime.TotalHours, 2),
                Late = Math.Round((decimal)log.TotalLate.TotalHours, 2)
            };
        }

        private void CloseEdit()
        {
            editFor = null;
            editForm = new EditDailyForm();
        }

        private async Task SaveEdit()
        {
            if (editFor is null) return;
            try
            {
                var req = new EditDailyLogRequest
                {
                    Id = editFor.Id,
                    EmployeeId = editFor.EmployeeId,
                    EmployeeCode = editFor.EmployeeCode,
                    TimeIn = editFor.TimeIn,
                    TimeOut = editFor.TimeOut,
                    TotalOverTime = TimeSpan.FromHours((double)editForm.OverTime),
                    TotalLate = TimeSpan.FromHours((double)editForm.Late),
                    Date = editFor.Date,
                    Status = editForm.Status,
                    Notes = editForm.Notes ?? string.Empty
                };

                await Api.EditDailyLogAsync(req);
                status.Success($"Attendance updated for {editFor.EmployeeName}.");
                CloseEdit();
                await LoadTodayAsync();
            }
            catch (ApiException ex)
            {
                status.Error(ex.Message);
            }
        }

        private sealed class LeaveForm
        {
            public int Reason { get; set; }
            public decimal Days { get; set; } = 1;
            public string Notes { get; set; } = string.Empty;
            public DateOnly ToDate { get; set; }
            public DateOnly Date { get; set; }
        }

        private sealed class EditDailyForm
        {
            public int Status { get; set; }
            public decimal OverTime { get; set; }
            public decimal Late { get; set; }
            [System.ComponentModel.DataAnnotations.MaxLength(250, ErrorMessage = "Notes must not exceed 250 characters.")]
            public string Notes { get; set; } = string.Empty;
        }
    }
}
