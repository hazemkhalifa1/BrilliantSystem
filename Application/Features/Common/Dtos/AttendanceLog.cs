namespace BrilliantSystem.Application.Features.Common.Dtos
{
    public class AttendanceLog
    {
        public string EmployeeCode { get; set; }
        public DateTime DateTime { get; set; }
        public int Type { get; set; } // 0=IN, 1=OUT
    }
}
