using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Application.Interfaces;
using Interop.ZKemKeeper;

namespace BrilliantSystem.Application.Services
{
    public class ZKTecoService : IZKTecoService
    {
        // رسمياً: الزم تشغيل الـ process بتاع الـ host على 32-bit (x86)
        // عشان الـ zkemkeeper.dll هي COM native 32-bit.
        public Task<List<AttendanceLog>> GetAttendanceLogsAsync(string ip, int port, int password = 0, CancellationToken cancellationToken = default)
        {
            var logs = new List<AttendanceLog>();
            var zk = new CZKEMClass();

            try
            {
                if (password != 0)
                    zk.SetCommPassword(password);

                zk.MachineNumber = 1;

                bool connected = zk.Connect_Net(ip, port);
                if (!connected)
                    throw new Exception($"ZKTeco device unreachable at {ip}:{port}. Check device power, network cable, and IP configuration.");

                zk.EnableDevice(1, false);

                bool readOk = zk.ReadAllGLogData(1);
                if (!readOk)
                    throw new Exception("ZKTeco: failed to read attendance log data from device.");

                string? enroll = null;
                int verify = 0, inout = 0, yr = 0, mo = 0, dy = 0, hr = 0, mi = 0, sc = 0, wc = 0;

                while (true)
                {
                    enroll = null; verify = 0; inout = 0;
                    yr = 0; mo = 0; dy = 0; hr = 0; mi = 0; sc = 0; wc = 0;

                    bool ok = zk.SSR_GetGeneralLogData(1,
                        out enroll, out verify, out inout,
                        out yr, out mo, out dy, out hr, out mi, out sc,
                        ref wc);

                    if (!ok || string.IsNullOrEmpty(enroll))
                        break;

                    DateTime time;
                    try
                    {
                        time = new DateTime(yr >= 2000 ? yr : 2000, Math.Max(1, mo), Math.Max(1, dy), Math.Max(0, hr), Math.Max(0, mi), Math.Max(0, sc));
                    }
                    catch
                    {
                        continue;
                    }

                    logs.Add(new AttendanceLog
                    {
                        EmployeeCode = enroll!,
                        DateTime = time,
                        Type = inout
                    });
                }
            }
            finally
            {
                try { zk.EnableDevice(1, true); } catch { }
                try { zk.Disconnect(); } catch { }
            }

            return Task.FromResult(logs);
        }
    }
}
