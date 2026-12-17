using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Employees.Dtos
{
    public class EmployeeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime Birthday { get; set; }
        public string CompanyPhoneNumber { get; set; } = string.Empty;
        public string PersonalPhoneNumber { get; set; } = string.Empty;
        public string TitleSpec { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int EmployeeCode { get; set; }
        public int Age { get; set; }
        public bool IsDisability { get; set; }
        public bool DocumentStatus { get; set; }
        public DateTime HiringDate { get; set; }
        public DateOnly? LastContractRenewDate { get; set; }
        public EmployeeType EmployeeType { get; set; }
        public string ContractType { get; set; } = string.Empty;
        public bool SocialInsurance { get; set; }
        public bool MedicalGovInsurance { get; set; }
        public bool Have30 { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public decimal Imprest { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid HiringDocTypeId { get; set; }
        public Guid ShiftId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;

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
                EmployeeType = e.EmployeeType,
                HiringDate = e.HiringDate,
                LastContractRenewDate = e.ContractRenews
                    .OrderByDescending(c => c.RenewDate)
                    .Select(c => (DateOnly?)c.RenewDate)
                    .FirstOrDefault(),
                ContractType = e.ContractType.ToString(),
                SocialInsurance = e.SocialInsurance,
                MedicalGovInsurance = e.MedicalGovInsurance,
                Status = e.Status.ToString(),
                DocumentStatus = !e.HiringDocType.HiringDocs
                    .Any(hd => !e.EmployeeHiringDocs.Any(ehd => ehd.HiringDocId == hd.Id)),
                Salary = e.Salary,
                Imprest = e.Imprest,
                DepartmentName = e.Department.Name,
                Have30 = e.Have30,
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
