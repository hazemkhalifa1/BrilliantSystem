namespace BrilliantSystem.Web.Models;

public class EmployeeDto
{
    public Guid Id { get; set; }
    public int EmployeeType { get; set; }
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
}