using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Employees.Dtos
{
    public class EmployeeProfileDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CompanyPhoneNumber { get; set; } = null!;
        public string PersonalPhoneNumber { get; set; } = null!;
        public string TitleSpec { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public int Age { get; set; }
        public bool IsDisability { get; set; }
        public TimeSpan TotalLate { get; set; }
        public int TotalAttendance { get; set; }
        public TimeSpan TotalOvertime { get; set; }
        public DateTime HiringDate { get; set; }
        public DateOnly? LastContractRenewDate { get; set; }
        public EmployeeType EmployeeType { get; set; }
        public DateTime Birthday { get; set; }
        public string ContractType { get; set; } = string.Empty;
        public decimal TotalLeaveRecordTaken { get; set; }
        public int EmployeeCode { get; set; }
        public string Email { get; set; } = string.Empty;
        public bool SocialInsurance { get; set; }
        public bool MedicalGovInsurance { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal AnnualBalance { get; set; }
        public bool DocumentStatus { get; set; } = false;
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
        public DateOnly? RenewContractDate
        {
            get
            {
                if (LastContractRenewDate is { } last)
                    return last;

                if (HiringDate == default)
                    return null;

                return null;
            }
        }

        public static Expression<Func<Employee, EmployeeProfileDto>> ToDto =>
            e => new EmployeeProfileDto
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
                EmployeeType = e.EmployeeType,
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
                DocumentStatus = !e.HiringDocType.HiringDocs
                    .Any(hd => !e.EmployeeHiringDocs.Any(ehd => ehd.HiringDocId == hd.Id)),
                Salary = e.Salary,
                Imprest = e.Imprest,
                RemainingBalance = e.GetRemainingBalance(),
                DepartmentName = e.Department.Name,
                HiringDocTypeName = e.HiringDocType.Name,
                ShiftName = e.Shift.Name,
                TotalLeaveRecordTaken = e.TotalLeaveRecordTaken,
                Have30 = e.Have30,
                EmployeeCustodies = e.EmployeeCustodies,
                EmployeePermissions = e.EmployeePermissions,
                EmployeeWarning = e.EmployeeWarning
            };

        public void NormalizeText()
        {
            Name = TextInput.SingleLine(Name);
            TitleSpec = TextInput.SingleLine(TitleSpec);
            Email = TextInput.SingleLine(Email);
            PersonalPhoneNumber = TextInput.SingleLine(PersonalPhoneNumber);
            CompanyPhoneNumber = TextInput.SingleLine(CompanyPhoneNumber);
        }
    }
}
