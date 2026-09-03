using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Advances.Commands.DeleteAdvance
{
    public record DeleteAdvanceCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
    }
}
