using BrilliantSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace BrilliantSystem.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string EmployeeCode { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string PersonalPhoneNumber { get; set; } = null!;
        public string CompanyPhoneNumber { get; set; } = null!;
        public string GraduationUniversity { get; set; } = null!;
        public string TitleSpec { get; set; } = null!;
        public EmployeeLevels Level { get; set; }
        public int Age { get; set; }
        public bool IsDisability { get; set; }
        public int YearsOfExperience { get; set; }
        public DateTime HiringDate { get; set; }
        public ContractType ContractType { get; set; }
        public bool SocialInsurance { get; set; }
        public bool MedicalGovInsurance { get; set; }
        public EmployeeStatus Status { get; set; }
        public decimal Salary { get; set; }
        public decimal Imprest { get; set; }

        // Foreign Keys

        public Guid ShiftId { get; set; }
        public Guid HiringDocTypeId { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid? AccountId { get; set; }
        public Guid? ApplicationUserId { get; set; }

        // Navigation Properties

        [ForeignKey(nameof(HiringDocTypeId))]
        public HiringDocType HiringDocType { get; set; } = null!;

        public Account? Account { get; set; }

        [ForeignKey(nameof(ShiftId))]
        public Shift Shift { get; set; } = null!;

        public List<EmployeeHiringDoc> EmployeeHiringDocs { get; set; } = null!;

        [ForeignKey(nameof(DepartmentId))]
        public Department Department { get; set; } = null!;

        [ForeignKey(nameof(ApplicationUserId))]
        public ApplicationUser ApplicationUser { get; set; } = null!;

        public List<LeaveRecord> LeaveRecords { get; set; } = null!;
        public List<ExitPermit> ExitPermits { get; set; } = null!;
        public List<DailyAttendanceLog> DailyAttendanceLogs { get; set; } = null!;

        // Additional Properties
        public int GetServiceMonths() =>
            ((DateTime.Now.Year - HiringDate.Year) * 12)
            + DateTime.Now.Month - HiringDate.Month
            - (DateTime.Now.Day < HiringDate.Day ? 1 : 0);

        public decimal GetServiceYears() =>
            GetServiceMonths() / 12m;

        public decimal GetAnnualLeaveEntitlement() =>
            IsDisability ? 45 :
            (Age >= 50 || GetServiceMonths() >= 120) ? 30 :
            GetServiceMonths() < 6 ? 0 :
            GetServiceMonths() < 12 ? GetServiceMonths() * 15m / 12m :
            21;
    }
}