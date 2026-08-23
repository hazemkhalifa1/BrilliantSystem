using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Banks.Dtos;

namespace BrilliantSystem.Application.Features.Banks.Commands.UpdateBank
{
    public record UpdateBankCommand : ICommand<BankDto>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}