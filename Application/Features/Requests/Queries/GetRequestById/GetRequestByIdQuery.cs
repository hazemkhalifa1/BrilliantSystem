using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Features.Requests.Queries.GetRequestById
{
    public record GetRequestByIdQuery(Guid Id) : IQuery<RequestDto>;
}