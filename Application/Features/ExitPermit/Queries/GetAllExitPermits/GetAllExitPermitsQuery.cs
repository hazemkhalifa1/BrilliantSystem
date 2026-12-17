using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ExitPermits.Dtos;
using BrilliantSystem.Domain.Enums;

namespace BrilliantSystem.Application.Features.ExitPermits.Queries.GetAllExitPermits
{
    public record GetAllExitPermitsQuery : IQuery<PagedResult<ExitPermitDto>>
    {
        public string? Search { get; set; }
        public DateOnly? From { get; set; }
        public DateOnly? To { get; set; }
        public Guid? EmployeeId { get; set; }
        public EmployeeType? EmployeeType { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }
}
