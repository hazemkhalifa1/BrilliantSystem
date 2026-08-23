using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Banks.Dtos;

namespace BrilliantSystem.Application.Features.Banks.Queries.GetBankById
{
    public record GetBankByIdQuery : IQuery<BankDto>
    {
        public Guid Id { get; set; }
    }
}