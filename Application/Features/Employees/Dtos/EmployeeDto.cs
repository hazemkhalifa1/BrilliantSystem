using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Employees.Dtos
{
    public class EmployeeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string GraduationUniversity { get; set; } = string.Empty;
        public string TitleSpec { get; set; } = string.Empty;
        public string Level { get; set; } = string.Empty;
        public int Age { get; set; }
        public bool IsDisability { get; set; }
        public int YearsOfExperience { get; set; }
        public DateTime HiringDate { get; set; }
        public string ContractType { get; set; } = string.Empty;
        public bool SocialInsurance { get; set; }
        public bool MedicalGovInsurance { get; set; }
        public string Status { get; set; } = string.Empty;
        public decimal AnnualBalance { get; set; }
        public decimal DueBalance { get; set; }
        public decimal Salary { get; set; }
        public decimal Imprest { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public string HiringDocTypeName { get; set; } = string.Empty;

        public static Expression<Func<Employee, EmployeeDto>> ToDto =>
            e => new EmployeeDto
            {
                Id = e.Id,
                Name = e.Name,
                GraduationUniversity = e.GraduationUniversity,
                TitleSpec = e.TitleSpec,
                Level = e.Level.ToString(),
                Age = e.Age,
                IsDisability = e.IsDisability,
                YearsOfExperience = e.YearsOfExperience,
                HiringDate = e.HiringDate,
                ContractType = e.ContractType.ToString(),
                SocialInsurance = e.SocialInsurance,
                MedicalGovInsurance = e.MedicalGovInsurance,
                Status = e.Status.ToString(),
                AnnualBalance = e.AnnualBalance,
                DueBalance = e.DueBalance,
                Salary = e.Salary,
                Imprest = e.Imprest,
                DepartmentName = e.Department.Name,
                HiringDocTypeName = e.HiringDocType.Name
            };
    }
}
