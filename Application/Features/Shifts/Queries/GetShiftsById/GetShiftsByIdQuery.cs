using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Shifts.Dtos;

namespace BrilliantSystem.Application.Features.Shifts.Queries.GetShiftsById
{
    public record GetShiftsByIdQuery(Guid Id) : IQuery<ShiftDto>;
}
