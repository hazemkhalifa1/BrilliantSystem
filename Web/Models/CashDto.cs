namespace BrilliantSystem.Web.Models;

public class CashDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public Guid AccountId { get; set; }
    public List<MonetaryCategoryDto> MonetaryCategories { get; set; } = new();
    public List<CashTransactionDto> CashTransactions { get; set; } = new();
    public List<CashAdvanceDto> Advances { get; set; } = new();
}

public class CashTransactionDto
{
    public Guid Id { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateOnly Date { get; set; }
    public string DocNum { get; set; } = string.Empty;
    public int TransactionType { get; set; }
    public Guid CashId { get; set; }
    public Guid AccountId { get; set; }
}

public class CashAdvanceDto
{
    public Guid Id { get; set; }
    public int AdvanceNum { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateOnly Date { get; set; }
}

public class MonetaryCategoryDto
{
    public Guid Id { get; set; }
    public decimal Category { get; set; }
    public int Balance { get; set; }
}

public class CashSaveRequest
{
    public string Name { get; set; } = string.Empty;
    public decimal Balance { get; set; }
    public List<MonetaryCategoryDto> MonetaryCategories { get; set; } = new();
}

public class CashTransactionSaveRequest
{
    public Guid CashId { get; set; }
    public Guid AccountId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Now);
    public string DocNum { get; set; } = string.Empty;
    public int TransactionType { get; set; }
    public List<CashTransactionMonetaryCategoryDto> CashTransactionMonetaryCategories { get; set; } = new();
}

public class CashTransactionMonetaryCategoryDto
{
    public Guid MonetaryCategoryId { get; set; }
    public decimal Category { get; set; }
    public int Amount { get; set; }
}
