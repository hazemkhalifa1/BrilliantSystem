namespace BrilliantSystem.Web.Models;

public class EmployeeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string GraduationUniversity { get; set; } = string.Empty;
    public string TitleSpec { get; set; } = string.Empty;
    public string Level { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public int Age { get; set; }
    public bool IsDisability { get; set; }
    public int YearsOfExperience { get; set; }
    public DateTime HiringDate { get; set; }
    public string ContractType { get; set; } = string.Empty;
    public bool SocialInsurance { get; set; }
    public bool MedicalGovInsurance { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal AnnualBalance { get; set; }
    public decimal Salary { get; set; }
    public decimal Imprest { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid HiringDocTypeId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public string HiringDocTypeName { get; set; } = string.Empty;
}
