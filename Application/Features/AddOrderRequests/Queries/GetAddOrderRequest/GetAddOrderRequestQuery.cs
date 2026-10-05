using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.AddOrderRequests.Dtos;

namespace BrilliantSystem.Application.Features.AddOrderRequests.Queries.GetAddOrderRequest
{
    public class GetAddOrderRequestQuery : IQuery<AddOrderRequestDto>
    {
        public Guid RequestId { get; set; }
        public Guid UserId { get; set; }
    }
}