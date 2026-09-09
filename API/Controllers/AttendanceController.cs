using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Attendance.Dtos;
using BrilliantSystem.Application.Features.Attendance.Queries.GetDailyLogs;
using BrilliantSystem.Domain.Common;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{

    public class AttendanceController : BaseAPIController
    {
        [HttpGet("GetDailyLogs")]
        [Authorize(Policy = Permissions.Attendance.View)]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<DalyAttendanceLogDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetDailyLogs(
            int page = 1,
            int pageSize = 20,
            string? employeeCode = null,
            DateOnly? fromDate = null,
            DateOnly? toDate = null)
        {
            var query = new GetDailyLogsQuery
            {
                Page = page,
                PageSize = pageSize,
                EmployeeCode = employeeCode,
                FromDate = fromDate,
                ToDate = toDate
            };
            var result = await Mediator.Send(query);
            return Ok(ApiResponse<PagedResult<DalyAttendanceLogDto>>.SuccessResult(result));
        }
    }
}
