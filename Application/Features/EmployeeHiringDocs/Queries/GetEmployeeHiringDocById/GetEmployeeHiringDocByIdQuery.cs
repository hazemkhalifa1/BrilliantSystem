using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Queries.GetEmployeeHiringDocById
{
    public record GetEmployeeHiringDocByIdQuery(Guid Id) : IQuery<EmployeeHiringDocDto>;
}
