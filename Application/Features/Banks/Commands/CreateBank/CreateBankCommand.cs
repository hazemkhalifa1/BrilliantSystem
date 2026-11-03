using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Banks.Commands.CreateBank
{
    public record CreateBankCommand : ICommand<bool>
    {
        public string Name { get; set; } = string.Empty;
    }
}