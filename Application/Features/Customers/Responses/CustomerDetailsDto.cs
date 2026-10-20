using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Features.Customers.Responses
{
    public record CustomerDetailsDto
    {
        public CustomerResponse Customer { get; set; } = null!;
        public List<CashTransactionDto> CustomerCashTransaction { get; set; } = new List<CashTransactionDto>();
    }
}
