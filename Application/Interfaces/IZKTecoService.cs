using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Interfaces
{
    public interface IZKTecoService
    {
        public Task<List<AttendanceLog>> GetAttendanceLogsAsync(string ip, int port, int password = 0, CancellationToken cancellationToken = default);
    }
}
