namespace BrilliantSystem.Web.Models;

public class EmployeeSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public int EmployeeCode { get; set; }
    public string Email { get; set; } = string.Empty;
    public string CompanyPhoneNumber { get; set; } = string.Empty;
    public string PersonalPhoneNumber { get; set; } = string.Empty;
    public string TitleSpec { get; set; } = string.Empty;
    public int Level { get; set; }
    public int Age { get; set; }
    public int EmployeeType { get; set; }
    public bool IsDisability { get; set; }
    public DateTime Birthday { get; set; }
    public DateTime HiringDate { get; set; } = DateTime.Today;
    public int ContractType { get; set; }
    public bool Have30 { get; set; }
    public bool SocialInsurance { get; set; }
    public bool MedicalGovInsurance { get; set; }
    public int Status { get; set; }
    public decimal Salary { get; set; }
    public decimal Imprest { get; set; }
    public Guid HiringDocTypeId { get; set; }
    public Guid DepartmentId { get; set; }
    public Guid ShiftId { get; set; }
}
