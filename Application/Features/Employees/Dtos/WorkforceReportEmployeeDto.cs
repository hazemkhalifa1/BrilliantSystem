using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Employees.Dtos
{
    public record WorkforceReportEmployeeDto
    {
        public Guid Id { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public int ContractType { get; set; }
        public DateTime HiringDate { get; set; }

        /// <summary>For leavers: current status (Inactive/Terminated).</summary>
        public int Status { get; set; }

        /// <summary>Proxy date used to place a leaver in the period (UpdatedAt, else CreatedAt).</summary>
        public DateTime LastUpdated { get; set; }

        public EmployeeStatus StatusEnum => (EmployeeStatus)Status;
    }
}
