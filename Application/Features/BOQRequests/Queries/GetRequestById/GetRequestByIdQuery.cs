using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BOQRequests.Dtos;

namespace BrilliantSystem.Application.Features.BOQRequests.Queries.GetRequestById
{
    public record GetRequestByIdQuery(Guid RequestId) : IQuery<BOQRequestDto>;
}
