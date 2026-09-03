namespace BrilliantSystem.Application.Features.Attendance.Dtos
{
    public class AttendanceLogDto
    {
        public int Id { get; set; }
        public int AttendanceDeviceTypeId { get; set; }
        public string DeviceTypeName { get; set; }
        public string ModelNo { get; set; }
        public int DeviceMachineNo { get; set; }
        public string IPAddress { get; set; }
        public int Port { get; set; }
        public int StatusChgUserId { get; set; }
        public string ClientAlias { get; set; }
    }
}
