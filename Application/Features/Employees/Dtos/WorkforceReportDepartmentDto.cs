namespace BrilliantSystem.Application.Features.Employees.Dtos
{
    public record WorkforceReportDepartmentDto
    {
        public string DepartmentName { get; set; } = string.Empty;
        public int Total { get; set; }
        public int Active { get; set; }
        public int Inactive { get; set; }
        public int Terminated { get; set; }
        public int NewHires { get; set; }
        public int Left { get; set; }
    }
}
