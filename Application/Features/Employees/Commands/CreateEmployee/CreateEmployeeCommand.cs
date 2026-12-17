using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Employees.Commands.CreateEmployee
{
    public record CreateEmployeeCommand : IQuery<bool>
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = null!;
        public string CompanyPhoneNumber { get; set; } = null!;
        public string PersonalPhoneNumber { get; set; } = null!;
        public string TitleSpec { get; set; } = string.Empty;
        public EmployeeLevels Level { get; set; }
        public int EmployeeCode { get; set; }
        public bool IsDisability { get; set; }
        public EmployeeType EmployeeType { get; set; }
        public Guid ShiftId { get; set; }
        public bool Have30 { get; set; }
        public DateTime HiringDate { get; set; }
        public DateTime Birthday { get; set; }
        public ContractType ContractType { get; set; }
        public bool SocialInsurance { get; set; }
        public bool MedicalGovInsurance { get; set; }
        public EmployeeStatus Status { get; set; }
        public decimal Salary { get; set; }
        public Guid HiringDocTypeId { get; set; }
        public Guid DepartmentId { get; set; }

        public static Employee ToEntity(CreateEmployeeCommand command)
        {
            return new Employee
            {
                Name = TextInput.SingleLine(command.Name),
                CompanyPhoneNumber = command.CompanyPhoneNumber,
                PersonalPhoneNumber = command.PersonalPhoneNumber,
                TitleSpec = command.TitleSpec,
                EmployeeCode = command.EmployeeCode,
                Email = command.Email,
                Level = command.Level,
                BirthDay = command.Birthday,
                ShiftId = command.ShiftId,
                IsDisability = command.IsDisability,
                EmployeeType = command.EmployeeType,
                HiringDate = command.HiringDate,
                ContractType = command.ContractType,
                SocialInsurance = command.SocialInsurance,
                MedicalGovInsurance = command.MedicalGovInsurance,
                Status = command.Status,
                Salary = command.Salary,
                HiringDocTypeId = command.HiringDocTypeId,
                DepartmentId = command.DepartmentId,
                Have30 = command.Have30,
                EmployeeCustodies = new List<string>(),
                EmployeePermissions = new List<string>(),
                EmployeeWarning = new List<string>()
            };
        }
    }
}
