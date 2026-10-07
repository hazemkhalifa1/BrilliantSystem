using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ReleaseOrderRequests.Dtos;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Queries.GetReleaseOrderById
{
    public record GetReleaseOrderByIdQuery : IQuery<ReleaseOrderDto>
    {
        public Guid ReleaseOrderId { get; set; }

        public GetReleaseOrderByIdQuery(Guid releaseOrderId)
        {
            ReleaseOrderId = releaseOrderId;
        }
    }
}