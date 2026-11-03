using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Banks.Commands.UpdateBank
{
    public record UpdateBankCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}