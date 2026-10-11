using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.AddOrders.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.AddOrders.Queries.GetAddOrderById
{
    public class GetAddOrderByIdQueryHandler : IQueryHandler<GetAddOrderByIdQuery, AddOrderDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAddOrderByIdQueryHandler> _logger;

        public GetAddOrderByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAddOrderByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<AddOrderDto> Handle(GetAddOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var addOrder = await _unitOfWork.Repository<AddOrder>().Query(a => a.RequestId == request.RequestId)
               .Select(AddOrderDto.ToDto)
               .FirstOrDefaultAsync(cancellationToken);

            if (addOrder == null)
            {
                _logger.LogWarning("AddOrder with Id {RequestId} not found.", request.RequestId);
                throw new KeyNotFoundException($"AddOrder with Id {request.RequestId} not found.");
            }
            return addOrder;
        }
    }
}
