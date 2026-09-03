using BrilliantSystem.Application.Features.Attendance.Queries.GetAllLogs;
using Microsoft.AspNetCore.Mvc;

namespace BrilliantSystem.Api.Controllers
{

    public class ZKTecoController : BaseAPIController
    {
        [HttpGet("GetAllLogs")]
        public async Task<IActionResult> GetAllLogs(int page = 1, int pageSize = 20)
        {
            var query = new GetAllLogsQuery
            {
                Page = page,
                PageSize = pageSize
            };
            var result = await Mediator.Send(query);
            return Ok(result);
        }
    }
}
