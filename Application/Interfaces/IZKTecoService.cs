using BrilliantSystem.Application.Common.Dtos;

namespace BrilliantSystem.Application.Interfaces
{
    public interface IZKTecoService
    {
        public Task<List<AttendanceLog>> GetAttendanceLogsAsync(string ip, int port, int password = 0);
    }
}
