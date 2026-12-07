using Microsoft.AspNetCore.Components.Forms;

namespace BrilliantSystem.Web.Models;

public class CustomerSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public List<ContactPersonDto> ContactPeople { get; set; } = new();

    public IBrowserFile? TaxCardDocument { get; set; }
    public IBrowserFile? CommercialRegisterDocument { get; set; }
    public IBrowserFile? VatCertificateDocument { get; set; }
    public IBrowserFile? ManufacturingCertificateDocument { get; set; }
}
