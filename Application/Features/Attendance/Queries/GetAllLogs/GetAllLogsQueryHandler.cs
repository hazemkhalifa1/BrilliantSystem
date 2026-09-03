using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Dtos;
using BrilliantSystem.Application.Interfaces;

namespace BrilliantSystem.Application.Features.Attendance.Queries.GetAllLogs
{
    public class GetAllLogsQueryHandler : IQueryHandler<GetAllLogsQuery, List<AttendanceLog>>
    {
        private readonly IZKTecoService _zkBL;

        public GetAllLogsQueryHandler(IZKTecoService zkBL)
        {
            _zkBL = zkBL;
        }

        public async Task<List<AttendanceLog>> Handle(GetAllLogsQuery request, CancellationToken cancellationToken)
        {

            var result = await _zkBL.GetAttendanceLogsAsync("192.168.1.210", 4370);
            return result;
        }
    }
}
