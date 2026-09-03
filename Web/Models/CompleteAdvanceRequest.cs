namespace BrilliantSystem.Web.Models;

public class CompleteAdvanceRequest
{
    public Guid UserId { get; set; }
    public Guid Id { get; set; }
    public List<CompleteCashTransactionDto> CashTransactionDtos { get; set; } = new();
    public List<AdvanceMonetaryCategoryDto> AdvanceMonetaryCategoryDtos { get; set; } = new();
}

public class CompleteCashTransactionDto
{
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
    public int TransactionType { get; set; }
    public Guid AccountId { get; set; }
    public string AccountName { get; set; } = string.Empty;
}
