using BrilliantSystem.Application.Common;
using MediatR;

namespace BrilliantSystem.Application.Features.Accounts.Commands.RenameAccount
{
    public record RenameAccountCommand : ICommand<Unit>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }
}