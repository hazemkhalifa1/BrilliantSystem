using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.PurchaseOrderRequests.Dtos;

namespace BrilliantSystem.Application.Features.PurchaseOrderRequests.Queries
{
    public class GetPurchaseOrderRequestQuery : IQuery<PurchaseOrderRequestDto>
    {
        public Guid RequestId { get; set; }
        public Guid UserId { get; set; }
    }
}