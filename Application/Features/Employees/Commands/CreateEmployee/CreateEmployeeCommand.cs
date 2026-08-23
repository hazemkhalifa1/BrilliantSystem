using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Employees.Commands.CreateEmployee
{
    public record CreateEmployeeCommand : IQuery<EmployeeDto>
    {
        public string Name { get; set; } = string.Empty;
        public string GraduationUniversity { get; set; } = string.Empty;
        public string TitleSpec { get; set; } = string.Empty;
        public EmployeeLevels Level { get; set; }
        public int Age { get; set; }
        public bool IsDisability { get; set; }
        public int YearsOfExperience { get; set; }
        public DateTime HiringDate { get; set; }
        public ContractType ContractType { get; set; }
        public bool SocialInsurance { get; set; }
        public bool MedicalGovInsurance { get; set; }
        public EmployeeStatus Status { get; set; }
        public decimal AnnualBalance { get; set; }
        public decimal DueBalance { get; set; }
        public decimal Salary { get; set; }
        public decimal Imprest { get; set; }
        public Guid HiringDocTypeId { get; set; }
        public Guid DepartmentId { get; set; }

        public static Employee ToEntity(CreateEmployeeCommand command)
        {
            return new Employee
            {
                Name = command.Name,
                GraduationUniversity = command.GraduationUniversity,
                TitleSpec = command.TitleSpec,
                Level = command.Level,
                Age = command.Age,
                IsDisability = command.IsDisability,
                YearsOfExperience = command.YearsOfExperience,
                HiringDate = command.HiringDate,
                ContractType = command.ContractType,
                SocialInsurance = command.SocialInsurance,
                MedicalGovInsurance = command.MedicalGovInsurance,
                Status = command.Status,
                AnnualBalance = command.AnnualBalance,
                DueBalance = command.DueBalance,
                Salary = command.Salary,
                Imprest = command.Imprest,
                HiringDocTypeId = command.HiringDocTypeId,
                DepartmentId = command.DepartmentId
            };
        }
    }
}
