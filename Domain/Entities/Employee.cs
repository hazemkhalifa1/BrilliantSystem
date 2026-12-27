using BrilliantSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace BrilliantSystem.Domain.Entities
{
    public class Employee : BaseEntity
    {
        public string Name { get; set; } = null!;
        public int EmployeeCode { get; set; }
        public string Email { get; set; } = null!;
        public string PersonalPhoneNumber { get; set; } = null!;
        public string CompanyPhoneNumber { get; set; } = null!;
        public string TitleSpec { get; set; } = null!;
        public EmployeeLevels Level { get; set; }
        public bool IsDisability { get; set; }
        public DateTime HiringDate { get; set; }
        public DateTime BirthDay { get; set; }
        public ContractType ContractType { get; set; }
        public bool SocialInsurance { get; set; }
        public bool Have30 { get; set; }
        public EmployeeType EmployeeType { get; set; }

        public List<string> EmployeeCustodies { get; set; } = null!;
        public List<ContractRenew> ContractRenews { get; set; } = new List<ContractRenew>();
        public List<string> EmployeePermissions { get; set; } = null!;
        public List<string> EmployeeWarning { get; set; } = null!;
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

        public decimal TotalLeaveRecordTaken
        {
            get
            {
                var annualStartDate = (IsDisability || Have30)
                    ? DateOnly.FromDateTime(HiringDate)
                    : DateOnly.FromDateTime(HiringDate.AddMonths(6));
                var today = DateOnly.FromDateTime(DateTime.Now);

                // لو عدينا يوم 25 ديسمبر (يعني من 26 لـ 31 ديسمبر)، بداية الدورة هي السنة الحالية
                // غير كدا بداية الدورة هي السنة اللي فاتت
                int startYear = (today.Month == 12 && today.Day >= 26)
                    ? today.Year
                    : today.Year - 1;

                var startDate = new DateOnly(startYear, 12, 26);
                var endDate = new DateOnly(startYear + 1, 12, 25);

                var total = LeaveRecords?
                    .Where(l => l.LeaveDate >= startDate && l.LeaveDate <= endDate
                        && l.LeaveDate >= annualStartDate
                        && (l.Reason == LeaveReason.A || l.Reason == LeaveReason.C || l.Reason == LeaveReason.S))
                    .Sum(l => l.Days) ?? 0;

                return total;
            }

        }

        // Additional Properties
        public int GetServiceMonths() =>
            ((DateTime.Now.Year - HiringDate.Year) * 12)
            + DateTime.Now.Month - HiringDate.Month
            - (DateTime.Now.Day < HiringDate.Day ? 1 : 0);

        public decimal GetServiceYears() =>
            GetServiceMonths() / 12m;

        public int GetAge() =>
            DateTime.Now.Year - BirthDay.Year
            - (DateTime.Now.DayOfYear < BirthDay.DayOfYear ? 1 : 0);

        public decimal GetAnnualLeaveEntitlement()
        {
            if (IsDisability)
                return 45;
            else if (Have30)
                return 30;
            else if (GetServiceMonths() >= 120)
                return 30;
            else if (GetServiceMonths() < 6)
                return 0;
            else if (GetServiceMonths() < 12)
                if (HiringDate.Year == DateTime.Now.Year || HiringDate.AddMonths(6).Year == DateTime.Now.Year)
                    return 15;
                else
                    return 21;
            else
                return 21;
        }


        public decimal GetRemainingBalance()
            => GetAnnualLeaveEntitlement() - TotalLeaveRecordTaken;


    }
}