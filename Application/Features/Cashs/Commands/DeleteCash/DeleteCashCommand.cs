using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Cashs.Commands.DeleteCash
{
    public record DeleteCashCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
    }
}
