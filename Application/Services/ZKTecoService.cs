using BrilliantSystem.Application.Common.Dtos;
using BrilliantSystem.Application.Interfaces;

namespace BrilliantSystem.Application.Services
{
    public class ZKTecoService : IZKTecoService
    {
        public async Task<List<AttendanceLog>> GetAttendanceLogsAsync(string ip, int port)
        {
            using var client = new ZKTecoTcpClient();

            await client.ConnectAsync(ip, port);
            await client.DisableDeviceAsync();
            var logs = await client.GetAttendanceLogsAsync();
            await client.EnableDeviceAsync();
            await client.DisconnectAsync();

            return logs;
        }
    }
}
