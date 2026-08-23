using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Banks.Dtos;

namespace BrilliantSystem.Application.Features.Banks.Commands.CreateBank
{
    public record CreateBankCommand : ICommand<BankDto>
    {
        public string Name { get; set; } = string.Empty;
    }
}