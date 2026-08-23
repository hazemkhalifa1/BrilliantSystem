using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Accounts.Commands.DeleteAccountCommand
{
    public record DeleteAccountCommand(Guid Id) : IQuery<bool>
    {
    }
}
