namespace BrilliantSystem.Application.Features.Employees.Dtos
{
    public record WorkforceReportDto
    {
        public DateOnly From { get; set; }
        public DateOnly To { get; set; }

        public int Total { get; set; }
        public int Active { get; set; }
        public int Inactive { get; set; }
        public int Terminated { get; set; }

        /// <summary>Employees hired inside the period.</summary>
        public int NewHires { get; set; }

        /// <summary>Employees not Active anymore, dated inside the period by their last update (proxy).</summary>
        public int Left { get; set; }

        /// <summary>Headcount split by month — or by year when the span is long.</summary>
        public List<WorkforceReportPeriodDto> Periods { get; set; } = new();

        public List<WorkforceReportDepartmentDto> Departments { get; set; } = new();
        public List<WorkforceReportEmployeeDto> NewHireRows { get; set; } = new();
        public List<WorkforceReportEmployeeDto> LeftRows { get; set; } = new();
    }
}
