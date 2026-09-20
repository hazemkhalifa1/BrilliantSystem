using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Employees.Commands.CreateEmployee
{
    public record CreateEmployeeCommand : IQuery<EmployeeDto>
    {
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = null!;
        public string Password { get; set; } = null!;
        public string GraduationUniversity { get; set; } = string.Empty;
        public string CompanyPhoneNumber { get; set; } = null!;
        public string PersonalPhoneNumber { get; set; } = null!;
        public string TitleSpec { get; set; } = string.Empty;
        public EmployeeLevels Level { get; set; }
        public string EmployeeCode { get; set; } = null!;
        public int Age { get; set; }
        public bool IsDisability { get; set; }
        public Guid ShiftId { get; set; }
        public int YearsOfExperience { get; set; }
        public DateTime HiringDate { get; set; }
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
                Name = command.Name,
                GraduationUniversity = command.GraduationUniversity,
                CompanyPhoneNumber = command.CompanyPhoneNumber,
                PersonalPhoneNumber = command.PersonalPhoneNumber,
                TitleSpec = command.TitleSpec,
                EmployeeCode = command.EmployeeCode,
                Email = command.Email,
                Level = command.Level,
                Age = command.Age,
                ShiftId = command.ShiftId,
                IsDisability = command.IsDisability,
                YearsOfExperience = command.YearsOfExperience,
                HiringDate = command.HiringDate,
                ContractType = command.ContractType,
                SocialInsurance = command.SocialInsurance,
                MedicalGovInsurance = command.MedicalGovInsurance,
                Status = command.Status,
                Salary = command.Salary,
                HiringDocTypeId = command.HiringDocTypeId,
                DepartmentId = command.DepartmentId
            };
        }
    }
}
