using BrilliantSystem.Api.Common;
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Dtos;
using BrilliantSystem.Application.Features.Attendance.Queries.GetAllLogs;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{

    public class ZKTecoController : BaseAPIController
    {
        [HttpGet("GetAllLogs")]
        [ProducesResponseType(typeof(ApiResponse<PagedResult<AttendanceLog>>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAllLogs(
            int page = 1,
            int pageSize = 20,
            string? employeeCode = null,
            DateTime? fromDate = null,
            DateTime? toDate = null)
        {
            try
            {
                var query = new GetAllLogsQuery
                {
                    Page = page,
                    PageSize = pageSize,
                    EmployeeCode = employeeCode,
                    FromDate = fromDate,
                    ToDate = toDate
                };
                var result = await Mediator.Send(query);
                return Ok(ApiResponse<PagedResult<AttendanceLog>>.SuccessResult(result));
            }
            catch (Exception ex)
            {
                return StatusCode(StatusCodes.Status503ServiceUnavailable,
                    ApiResponse<object>.FailureResult($"ZKTeco device unreachable (error: {ex.Message}). Check device power, network cable, and IP configuration."));
            }
        }
    }
}
