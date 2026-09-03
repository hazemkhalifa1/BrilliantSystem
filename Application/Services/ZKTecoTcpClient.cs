using BrilliantSystem.Application.Common.Dtos;
using System.Net.Sockets;
using System.Text;

namespace BrilliantSystem.Application.Services
{


    public class ZKTecoTcpClient : IDisposable
    {
        // Commands
        private const ushort CMD_CONNECT = 1000;
        private const ushort CMD_EXIT = 1001;
        private const ushort CMD_ENABLEDEVICE = 1002;
        private const ushort CMD_DISABLEDEVICE = 1003;
        private const ushort CMD_DATA_WRRQ = 1500;
        private const ushort CMD_PREPARE_DATA = 1501;
        private const ushort CMD_DATA = 1502;
        private const ushort CMD_FREE_DATA = 1502;
        private const ushort CMD_ACK_OK = 2000;

        private TcpClient _tcp;
        private NetworkStream _stream;
        private ushort _sessionId = 0;
        private ushort _replyId = 0;

        // ─── Connect ─────────────────────────────────────────────
        public async Task ConnectAsync(string ip, int port = 4370)
        {
            _tcp = new TcpClient();
            _tcp.ReceiveTimeout = 5000;
            _tcp.SendTimeout = 5000;
            await _tcp.ConnectAsync(ip, port);
            _stream = _tcp.GetStream();

            // أرسل CMD_CONNECT — session=0, reply=0
            await SendPacketAsync(CMD_CONNECT, Array.Empty<byte>());
            var resp = await ReceivePacketAsync();

            // الجهاز بيرد بـ session id في الـ header
            _sessionId = BitConverter.ToUInt16(resp, 4);
        }

        // ─── Disable / Enable ────────────────────────────────────
        public async Task DisableDeviceAsync()
        {
            await SendPacketAsync(CMD_DISABLEDEVICE, Array.Empty<byte>());
            await ReceivePacketAsync();
        }

        public async Task EnableDeviceAsync()
        {
            await SendPacketAsync(CMD_ENABLEDEVICE, Array.Empty<byte>());
            await ReceivePacketAsync();
        }

        // ─── Get Attendance Logs ──────────────────────────────────
        public async Task<List<AttendanceLog>> GetAttendanceLogsAsync()
        {
            // اطلب الـ attendance data — command string = "query"
            var cmd = Encoding.ASCII.GetBytes("query");
            await SendPacketAsync(CMD_DATA_WRRQ, cmd);

            // اجمع كل الـ data
            var allData = await ReadAllDataAsync();

            return ParseLogs(allData);
        }

        // ─── Disconnect ──────────────────────────────────────────
        public async Task DisconnectAsync()
        {
            await SendPacketAsync(CMD_EXIT, Array.Empty<byte>());
            _tcp.Close();
        }

        // ─── Send Packet ─────────────────────────────────────────
        private async Task SendPacketAsync(ushort command, byte[] data)
        {
            _replyId++;

            // TCP ZKTeco packet:
            // [4 bytes prefix] + [2 cmd] + [2 checksum] + [2 session] + [2 reply] + [data]
            var payload = new byte[8 + data.Length];
            BitConverter.GetBytes(command).CopyTo(payload, 0);
            BitConverter.GetBytes((ushort)0).CopyTo(payload, 2);        // checksum placeholder
            BitConverter.GetBytes(_sessionId).CopyTo(payload, 4);
            BitConverter.GetBytes(_replyId).CopyTo(payload, 6);
            data.CopyTo(payload, 8);

            // احسب الـ checksum وحطه
            var checksum = CalcChecksum(payload);
            BitConverter.GetBytes(checksum).CopyTo(payload, 2);

            // TCP prefix = طول الـ payload
            var packet = new byte[4 + payload.Length];
            BitConverter.GetBytes(payload.Length).CopyTo(packet, 0);
            payload.CopyTo(packet, 4);

            await _stream.WriteAsync(packet);
        }

        // ─── Receive Packet ──────────────────────────────────────
        private async Task<byte[]> ReceivePacketAsync()
        {
            // أول 4 bytes = الطول
            var lenBuf = new byte[4];
            await _stream.ReadExactlyAsync(lenBuf);
            var length = BitConverter.ToInt32(lenBuf, 0);

            var buf = new byte[length];
            await _stream.ReadExactlyAsync(buf);
            return buf;
        }

        // ─── Read All Data (handles multi-packet) ────────────────
        private async Task<byte[]> ReadAllDataAsync()
        {
            var first = await ReceivePacketAsync();
            var cmd = BitConverter.ToUInt16(first, 0);

            // لو CMD_PREPARE_DATA يبقى في data جاية في packets متعددة
            if (cmd == CMD_PREPARE_DATA)
            {
                var totalSize = BitConverter.ToInt32(first, 8);
                var buffer = new List<byte>();

                while (buffer.Count < totalSize)
                {
                    var chunk = await ReceivePacketAsync();
                    var chunkCmd = BitConverter.ToUInt16(chunk, 0);
                    if (chunkCmd == CMD_DATA)
                        buffer.AddRange(chunk[8..]); // تخطى الـ 8 byte header
                }

                return buffer.ToArray();
            }

            // لو data صغيرة جاية في رد واحد
            return first.Length > 8 ? first[8..] : Array.Empty<byte>();
        }

        // ─── Parse Logs ──────────────────────────────────────────
        private List<AttendanceLog> ParseLogs(byte[] data)
        {
            var logs = new List<AttendanceLog>();
            const int size = 40; // كل record = 40 byte
            var offset = 0;

            while (offset + size <= data.Length)
            {
                var rec = data[offset..(offset + size)];

                // User ID = أول 9 bytes نص ASCII
                var userId = Encoding.ASCII.GetString(rec, 0, 9)
                                           .Trim('\0', ' ');

                // Timestamp مخزن كـ 4 bytes integer (ZK time encoding)
                var zkTime = BitConverter.ToUInt32(rec, 24);
                var dt = DecodeZKTime(zkTime);

                var inOutMode = rec[28]; // 0=IN, 1=OUT

                if (!string.IsNullOrWhiteSpace(userId))
                {
                    logs.Add(new AttendanceLog
                    {
                        EmployeeCode = userId,
                        DateTime = dt,
                        Type = inOutMode
                    });
                }

                offset += size;
            }

            return logs;
        }

        // ─── ZK Time Decode ──────────────────────────────────────
        // ZKTeco بيخزن الوقت كـ integer مش كـ bytes منفصلة
        private static DateTime DecodeZKTime(uint t)
        {
            var second = t % 60; t /= 60;
            var minute = t % 60; t /= 60;
            var hour = t % 24; t /= 24;
            var day = t % 31 + 1; t /= 31;
            var month = t % 12 + 1; t /= 12;
            var year = (int)t + 2000;

            return new DateTime(year, (int)month, (int)day, (int)hour, (int)minute, (int)second);
        }

        // ─── Checksum ────────────────────────────────────────────
        private static ushort CalcChecksum(byte[] buf)
        {
            uint chk = 0;
            for (int i = 0; i < buf.Length; i += 2)
            {
                if (i + 1 < buf.Length)
                    chk += BitConverter.ToUInt16(buf, i);
                else
                    chk += buf[i];
            }
            while (chk >> 16 != 0)
                chk = (chk & 0xFFFF) + (chk >> 16);
            return (ushort)~chk;
        }

        public void Dispose() => _tcp?.Dispose();
    }
}