namespace BrilliantSystem.Web.Models;

public class EmployeeSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string GraduationUniversity { get; set; } = string.Empty;
    public string CompanyPhoneNumber { get; set; } = string.Empty;
    public string PersonalPhoneNumber { get; set; } = string.Empty;
    public string TitleSpec { get; set; } = string.Empty;
    public int Level { get; set; }
    public int Age { get; set; }
    public bool IsDisability { get; set; }
    public int YearsOfExperience { get; set; }
    public DateTime HiringDate { get; set; } = DateTime.Today;
    public int ContractType { get; set; }
    public bool SocialInsurance { get; set; }
    public bool MedicalGovInsurance { get; set; }
    public int Status { get; set; }
    public decimal AnnualBalance { get; set; }
    public decimal DueBalance { get; set; }
    public decimal Salary { get; set; }
    public decimal Imprest { get; set; }
    public Guid HiringDocTypeId { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid ShiftId { get; set; }
}
