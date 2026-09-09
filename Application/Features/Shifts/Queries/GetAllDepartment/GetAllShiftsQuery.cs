using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Shifts.Dtos;

namespace BrilliantSystem.Application.Features.Shifts.Queries.GetAllShift
{
    public record GetAllShiftsQuery : IQuery<PagedResult<ShiftDto>>
    {
        public string? Search { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
