using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Shifts.Commands.DeleteShift
{
    public record DeleteShiftCommand(Guid Id) : IQuery<bool>;
}
