namespace BrilliantSystem.Application.Features.Employees.Queries.ExportEmployeeDetails
{
    /// <summary>
    /// Flat snapshot of everything shown on the employee details page:
    /// the employee info plus leave records, exit permits and daily
    /// attendance logs inside an optional date range.
    /// </summary>
    public class EmployeeDetailsExportDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string TitleSpec { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public decimal RemainingBalance { get; set; } = 0;
        public string Level { get; set; } = string.Empty;
        public string ContractType { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PersonalPhoneNumber { get; set; } = string.Empty;
        public string CompanyPhoneNumber { get; set; } = string.Empty;
        public string ShiftName { get; set; } = string.Empty;
        public DateOnly? RenewContractDate { get; set; }
        public string HiringDocTypeName { get; set; } = string.Empty;
        public DateTime HiringDate { get; set; }
        public DateTime Birthday { get; set; }
        public int Age { get; set; }
        public decimal Salary { get; set; }
        public decimal AnnualBalance { get; set; }
        public decimal Imprest { get; set; }
        public bool SocialInsurance { get; set; }
        public bool MedicalGovInsurance { get; set; }
        public bool IsDisability { get; set; }

        // Totals computed over the requested period (same as the details page).
        public int TotalAttendance { get; set; }
        public TimeSpan TotalLate { get; set; }
        public TimeSpan TotalOvertime { get; set; }

        // The effective period of the export (null inputs resolved).
        public DateOnly From { get; set; }
        public DateOnly To { get; set; }

        public List<LeaveRow> Leaves { get; set; } = new();
        public List<PermitRow> Permits { get; set; } = new();
        public List<LogRow> Logs { get; set; } = new();

        /// <summary>Leave record overlapping the period (range [LeaveDate..ToDate] touches it).</summary>
        public class LeaveRow
        {
            public DateOnly LeaveDate { get; set; }
            public DateOnly ToDate { get; set; }
            public string Reason { get; set; } = string.Empty;
            public decimal Days { get; set; }
            public string Status { get; set; } = string.Empty;
            public string Notes { get; set; } = string.Empty;
        }

        /// <summary>Exit permit inside the period.</summary>
        public class PermitRow
        {
            public DateOnly Date { get; set; }
            public string Type { get; set; } = string.Empty;
            public double Hours { get; set; }
            public string Status { get; set; } = string.Empty;
            public string Notes { get; set; } = string.Empty;
        }

        /// <summary>Daily attendance log inside the period.</summary>
        public class LogRow
        {
            public DateOnly Date { get; set; }
            public DateTime? TimeIn { get; set; }
            public DateTime? TimeOut { get; set; }
            public TimeSpan Late { get; set; }
            public TimeSpan Overtime { get; set; }
            public string Status { get; set; } = string.Empty;
            public string Notes { get; set; } = string.Empty;
        }
    }
}
