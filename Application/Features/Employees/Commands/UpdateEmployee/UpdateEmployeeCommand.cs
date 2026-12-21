using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.Employees.Commands.UpdateEmployee
{
    public record UpdateEmployeeCommand : IQuery<bool>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string CompanyPhoneNumber { get; set; } = null!;
        public string PersonalPhoneNumber { get; set; } = null!;
        public string TitleSpec { get; set; } = string.Empty;
        public EmployeeLevels Level { get; set; }
        public int EmployeeCode { get; set; }
        public string Email { get; set; } = null!;
        public EmployeeType EmployeeType { get; set; } = EmployeeType.Employee;
        public bool IsDisability { get; set; }
        public DateTime HiringDate { get; set; }
        public DateTime BirthDay { get; set; }
        public ContractType ContractType { get; set; }
        public bool SocialInsurance { get; set; }
        public bool Have30 { get; set; }
        public bool MedicalGovInsurance { get; set; }
        public EmployeeStatus Status { get; set; }
        public decimal Salary { get; set; }
        public decimal Imprest { get; set; }
        public Guid HiringDocTypeId { get; set; }
        public Guid DepartmentId { get; set; }
        public Guid ShiftId { get; set; }

        public static Employee ToEntity(UpdateEmployeeCommand command, ref Employee entity)
        {
            entity.Name = TextInput.SingleLine(command.Name);
            entity.CompanyPhoneNumber = command.CompanyPhoneNumber;
            entity.PersonalPhoneNumber = command.PersonalPhoneNumber;
            entity.TitleSpec = command.TitleSpec;
            entity.Level = command.Level;
            entity.EmployeeCode = command.EmployeeCode;
            entity.Email = command.Email;
            entity.BirthDay = command.BirthDay;
            entity.ShiftId = command.ShiftId;
            entity.IsDisability = command.IsDisability;
            entity.HiringDate = command.HiringDate;
            entity.ContractType = command.ContractType;
            entity.SocialInsurance = command.SocialInsurance;
            entity.MedicalGovInsurance = command.MedicalGovInsurance;
            entity.Status = command.Status;
            entity.EmployeeType = command.EmployeeType;
            entity.Salary = command.Salary;
            entity.Have30 = command.Have30;
            entity.Imprest = command.Imprest;
            entity.HiringDocTypeId = command.HiringDocTypeId;
            entity.DepartmentId = command.DepartmentId;
            return entity;
        }
    }
}
