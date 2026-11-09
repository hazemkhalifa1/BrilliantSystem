using BrilliantSystem.Web.Models;
using System.Web;

namespace BrilliantSystem.Web.Services;

public class AttendanceService(ApiClient api)
{
    public Task<PagedDto<AttendanceLogDto>?> GetAllAsync(
        string? employeeCode = null,
        string? fromDate = null,
        string? toDate = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var qs = new List<string> { $"page={page}", $"pageSize={pageSize}" };

        if (!string.IsNullOrWhiteSpace(employeeCode))
            qs.Add($"employeeCode={HttpUtility.UrlEncode(employeeCode)}");

        if (!string.IsNullOrWhiteSpace(fromDate))
            qs.Add($"fromDate={HttpUtility.UrlEncode(fromDate)}");

        if (!string.IsNullOrWhiteSpace(toDate))
            qs.Add($"toDate={HttpUtility.UrlEncode(toDate)}");

        var url = $"Attendance/GetAllLogs?{string.Join("&", qs)}";
        return api.GetAsync<PagedDto<AttendanceLogDto>>(url, ct);
    }

    public Task<PagedDto<DailyAttendanceDto>?> GetDailyAsync(
        string? employeeCode = null,
        string? fromDate = null,
        string? toDate = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var qs = new List<string> { $"page={page}", $"pageSize={pageSize}" };

        if (!string.IsNullOrWhiteSpace(employeeCode))
            qs.Add($"employeeCode={HttpUtility.UrlEncode(employeeCode)}");

        if (!string.IsNullOrWhiteSpace(fromDate))
            qs.Add($"fromDate={HttpUtility.UrlEncode(fromDate)}");

        if (!string.IsNullOrWhiteSpace(toDate))
            qs.Add($"toDate={HttpUtility.UrlEncode(toDate)}");

        var url = $"Attendance/GetDailyLogs?{string.Join("&", qs)}";
        return api.GetAsync<PagedDto<DailyAttendanceDto>>(url, ct);
    }

    public Task<PagedDto<DailyAttendanceDto>?> GetTodayAsync(int page = 1, int pageSize = 20, CancellationToken ct = default)
        => api.GetAsync<PagedDto<DailyAttendanceDto>>($"Attendance/GetToday?page={page}&pageSize={pageSize}", ct);

    public Task<bool> EditDailyLogAsync(EditDailyLogRequest req, CancellationToken ct = default)
        => api.PutAsync<EditDailyLogRequest, bool>("Attendance/EditDailyLog", req, ct);

    public Task<AttendanceReportDto?> GetReportAsync(DateOnly? from = null, DateOnly? to = null, CancellationToken ct = default)
    {
        var qs = new List<string>();
        if (from.HasValue) qs.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) qs.Add($"to={to.Value:yyyy-MM-dd}");
        var url = qs.Count > 0 ? $"Attendance/report?{string.Join("&", qs)}" : "Attendance/report";
        return api.GetAsync<AttendanceReportDto>(url, ct);
    }

    public Task<byte[]> ExportReportAsync(DateOnly? from = null, DateOnly? to = null, CancellationToken ct = default)
    {
        var qs = new List<string>();
        if (from.HasValue) qs.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue) qs.Add($"to={to.Value:yyyy-MM-dd}");
        var url = qs.Count > 0 ? $"Attendance/report/export?{string.Join("&", qs)}" : "Attendance/report/export";
        return api.GetFileAsync(url, ct);
    }
}
