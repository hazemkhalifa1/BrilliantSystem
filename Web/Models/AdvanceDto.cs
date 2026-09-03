namespace BrilliantSystem.Web.Models;

public class AdvanceDto
{
    public Guid Id { get; set; }
    public int AdvanceNum { get; set; }
    public decimal Amount { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public string DocNum { get; set; } = string.Empty;
    public int AdvanceStutas { get; set; }
    public Guid CashId { get; set; }
    public string CashName { get; set; } = string.Empty;
    public List<AdvanceMonetaryCategoryDto> AdvanceMonetaryCategories { get; set; } = new();
    public List<AdvanceCashTransactionDto> CashTransactions { get; set; } = new();
}

public class AdvanceCashTransactionDto
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public string DocNum { get; set; } = string.Empty;
    public int TransactionType { get; set; }
}

public class AdvanceMonetaryCategoryDto
{
    public Guid MonetaryCategoryId { get; set; }
    public decimal Category { get; set; }
    public int Amount { get; set; }
}

public class AdvanceSaveRequest
{
    public decimal Amount { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string DocNum { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public Guid CashId { get; set; }
    public List<AdvanceMonetaryCategoryDto> AdvanceMonetaryCategoryDtos { get; set; } = new();
}
