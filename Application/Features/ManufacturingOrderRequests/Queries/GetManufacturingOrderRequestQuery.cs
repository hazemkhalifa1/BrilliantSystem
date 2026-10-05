using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ManufacturingOrderRequests.Dtos;

namespace BrilliantSystem.Application.Features.ManufacturingOrderRequests.Queries
{
    public class GetManufacturingOrderRequestQuery : IQuery<ManufacturingOrderRequestDto>
    {
        public Guid RequestId { get; set; }
        public Guid UserId { get; set; }
    }
}