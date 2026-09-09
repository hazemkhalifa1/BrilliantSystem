using BrilliantSystem.Application.Features.Common.Dtos;
using System.Net;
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
        private const ushort CMD_AUTH = 1102;
        private const ushort CMD_FREE_DATA = 1502;
        private const ushort CMD_ACK_OK = 2000;

        private UdpClient _udp;
        private IPEndPoint _endPoint;
        private ushort _sessionId = 0;
        private ushort _replyId = 0;

        // ─── Connect (UDP — no handshake, just store endpoint) ────
        public async Task ConnectAsync(string ip, int port = 4370)
        {
            _endPoint = new IPEndPoint(IPAddress.Parse(ip), port);
            _udp = new UdpClient();
            _udp.Client.ReceiveTimeout = 5000;
            _udp.Client.SendTimeout = 5000;
            _udp.Connect(_endPoint);

            // CMD_CONNECT to get session id
            await SendPacketAsync(CMD_CONNECT, Array.Empty<byte>());
            var resp = await ReceivePacketAsync();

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
            var cmd = Encoding.ASCII.GetBytes("query");
            await SendPacketAsync(CMD_DATA_WRRQ, cmd);

            var allData = await ReadAllDataAsync();

            return ParseLogs(allData);
        }

        // ─── Disconnect ──────────────────────────────────────────
        public async Task DisconnectAsync()
        {
            try
            {
                await SendPacketAsync(CMD_EXIT, Array.Empty<byte>());
            }
            catch { /* best effort */ }
            _udp?.Dispose();
        }

        // ─── Send Packet (UDP — no length prefix) ────────────────
        private async Task SendPacketAsync(ushort command, byte[] data)
        {
            _replyId++;

            // ZKTeco UDP packet:
            // [2 cmd] + [2 checksum] + [2 session] + [2 reply] + [data]
            var payload = new byte[8 + data.Length];
            BitConverter.GetBytes(command).CopyTo(payload, 0);
            BitConverter.GetBytes((ushort)0).CopyTo(payload, 2);        // checksum placeholder
            BitConverter.GetBytes(_sessionId).CopyTo(payload, 4);
            BitConverter.GetBytes(_replyId).CopyTo(payload, 6);
            data.CopyTo(payload, 8);

            var checksum = CalcChecksum(payload);
            BitConverter.GetBytes(checksum).CopyTo(payload, 2);

            await _udp.SendAsync(payload, payload.Length);
        }

        // ─── Receive Packet (UDP — full datagram) ─────────────────
        private async Task<byte[]> ReceivePacketAsync()
        {
            var result = await _udp.ReceiveAsync();
            return result.Buffer;
        }

        // ─── Read All Data (handles multi-packet) ────────────────
        private async Task<byte[]> ReadAllDataAsync()
        {
            var first = await ReceivePacketAsync();
            var cmd = BitConverter.ToUInt16(first, 0);

            if (cmd == CMD_PREPARE_DATA)
            {
                var totalSize = BitConverter.ToInt32(first, 8);
                var buffer = new List<byte>();

                while (buffer.Count < totalSize)
                {
                    var chunk = await ReceivePacketAsync();
                    var chunkCmd = BitConverter.ToUInt16(chunk, 0);
                    if (chunkCmd == CMD_DATA)
                        buffer.AddRange(chunk[8..]);
                }

                return buffer.ToArray();
            }

            return first.Length > 8 ? first[8..] : Array.Empty<byte>();
        }

        // ─── Parse Logs ──────────────────────────────────────────
        private List<AttendanceLog> ParseLogs(byte[] data)
        {
            var logs = new List<AttendanceLog>();
            const int size = 40;
            var offset = 0;

            while (offset + size <= data.Length)
            {
                var rec = data[offset..(offset + size)];

                var userId = Encoding.ASCII.GetString(rec, 0, 9)
                                           .Trim('\0', ' ');

                var zkTime = BitConverter.ToUInt32(rec, 24);
                var dt = DecodeZKTime(zkTime);

                var inOutMode = rec[28];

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

        public async Task AuthenticateAsync(int password)
        {
            var pwdBytes = BitConverter.GetBytes(password);
            await SendPacketAsync(CMD_AUTH, pwdBytes);
            var resp = await ReceivePacketAsync();

            var ackCmd = BitConverter.ToUInt16(resp, 0);
            if (ackCmd != CMD_ACK_OK && ackCmd != 2005)
                throw new Exception("فشل الـ Authentication — تأكد من الـ Password");
        }

        public void Dispose() => _udp?.Dispose();
    }
}
