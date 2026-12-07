using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Employees.Dtos
{
    public class EmployeeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string GraduationUniversity { get; set; } = string.Empty;
        public string CompanyPhoneNumber { get; set; } = null!;
        public string PersonalPhoneNumber { get; set; } = null!;
        public string TitleSpec { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public int Age { get; set; }
        public bool IsDisability { get; set; }
        public TimeSpan TotalLate { get; set; }
        public int TotalAttendance { get; set; }
        public TimeSpan TotalOvertime { get; set; }
        public int YearsOfExperience { get; set; }
        public DateTime HiringDate { get; set; }
        public DateOnly? LastContractRenewDate { get; set; }
        public DateTime Birthday { get; set; }
        public string ContractType { get; set; } = string.Empty;
        public string EmployeeCode { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool SocialInsurance { get; set; }
        public bool MedicalGovInsurance { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal AnnualBalance { get; set; }
        public decimal Salary { get; set; }
        public decimal Imprest { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid HiringDocTypeId { get; set; }
        public bool Have30 { get; set; }
        public decimal RemainingBalance { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string HiringDocTypeName { get; set; } = string.Empty;
        public Guid ShiftId { get; set; }
        public string ShiftName { get; set; } = string.Empty;
        public List<string> EmployeeCustodies { get; set; } = new();
        public List<string> EmployeePermissions { get; set; } = new();
        public List<string> EmployeeWarning { get; set; } = new();

        /// <summary>
        /// Next contract renewal date: one year after the latest signed
        /// renewal, or the hiring anniversary following the current year of
        /// service when no renewal has been recorded yet.
        /// </summary>
        public DateOnly? RenewContractDate
        {
            get
            {
                if (LastContractRenewDate is { } last)
                    return last;

                if (HiringDate == default)
                    return null;

                return DateOnly.FromDateTime(HiringDate.AddYears(ServiceYears));
            }
        }

        /// <summary>Completed years of service (mirrors <c>Employee.GetServiceYears</c>).</summary>
        private int ServiceYears
        {
            get
            {
                var now = DateTime.Now;
                var months = ((now.Year - HiringDate.Year) * 12)
                             + now.Month - HiringDate.Month
                             - (now.Day < HiringDate.Day ? 1 : 0);
                return months / 12;
            }
        }

        public static Expression<Func<Employee, EmployeeDto>> ToDto =>
            e => new EmployeeDto
            {
                DepartmentId = e.DepartmentId,
                HiringDocTypeId = e.HiringDocTypeId,
                Id = e.Id,
                Name = e.Name,
                Birthday = e.BirthDay,
                CompanyPhoneNumber = e.CompanyPhoneNumber,
                PersonalPhoneNumber = e.PersonalPhoneNumber,
                TitleSpec = e.TitleSpec,
                Level = e.Level.ToString(),
                Age = e.GetAge(),
                ShiftId = e.ShiftId,
                IsDisability = e.IsDisability,
                EmployeeCode = e.EmployeeCode,
                Email = e.Email,
                HiringDate = e.HiringDate,
                LastContractRenewDate = e.ContractRenews
                    .OrderByDescending(c => c.RenewDate)
                    .Select(c => (DateOnly?)c.RenewDate)
                    .FirstOrDefault(),
                ContractType = e.ContractType.ToString(),
                SocialInsurance = e.SocialInsurance,
                MedicalGovInsurance = e.MedicalGovInsurance,
                Status = e.Status.ToString(),
                AnnualBalance = e.GetAnnualLeaveEntitlement(),
                Salary = e.Salary,
                Imprest = e.Imprest,
                RemainingBalance = e.GetRemainingBalance(),
                DepartmentName = e.Department.Name,
                HiringDocTypeName = e.HiringDocType.Name,
                ShiftName = e.Shift.Name,
                Have30 = e.Have30,
                EmployeeCustodies = e.EmployeeCustodies,
                EmployeePermissions = e.EmployeePermissions,
                EmployeeWarning = e.EmployeeWarning
            };

        public static EmployeeDto FromEntity(Employee e) => new()
        {
            Id = e.Id,
            Name = e.Name,
            CompanyPhoneNumber = e.CompanyPhoneNumber,
            PersonalPhoneNumber = e.PersonalPhoneNumber,
            TitleSpec = e.TitleSpec,
            Level = e.Level.ToString(),
            Email = e.Email,
            Birthday = e.BirthDay,
            Age = e.GetAge(),
            IsDisability = e.IsDisability,
            HiringDate = e.HiringDate,
            LastContractRenewDate = e.ContractRenews is { Count: > 0 }
                ? e.ContractRenews.Max(c => c.RenewDate)
                : null,
            ContractType = e.ContractType.ToString(),
            SocialInsurance = e.SocialInsurance,
            MedicalGovInsurance = e.MedicalGovInsurance,
            Status = e.Status.ToString(),
            AnnualBalance = e.GetAnnualLeaveEntitlement(),
            Salary = e.Salary,
            RemainingBalance = e.GetRemainingBalance(),
            Imprest = e.Imprest,
            Have30 = e.Have30,
            DepartmentId = e.DepartmentId,
            HiringDocTypeId = e.HiringDocTypeId,
            DepartmentName = e.Department?.Name ?? string.Empty,
            HiringDocTypeName = e.HiringDocType?.Name ?? string.Empty,
            EmployeeCustodies = e.EmployeeCustodies ?? new(),
            EmployeePermissions = e.EmployeePermissions ?? new(),
            EmployeeWarning = e.EmployeeWarning ?? new()
        };

        /// <summary>
        /// Flattens values that were stored with embedded line breaks (legacy
        /// imports pasted with CR/LF), so a name never renders as two lines in
        /// a table or in an Excel export.
        /// </summary>
        public void NormalizeText()
        {
            Name = TextInput.SingleLine(Name);
            TitleSpec = TextInput.SingleLine(TitleSpec);
            EmployeeCode = TextInput.SingleLine(EmployeeCode);
            Email = TextInput.SingleLine(Email);
            PersonalPhoneNumber = TextInput.SingleLine(PersonalPhoneNumber);
            CompanyPhoneNumber = TextInput.SingleLine(CompanyPhoneNumber);
        }
    }
}
