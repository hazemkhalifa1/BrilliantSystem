using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.ProductWarehouses.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ProductWarehouses.Queries.GatProductWarehousesById
{
    public class GetProductWarehouseByIdQureyHandler : IQueryHandler<GetProductWarehouseByIdQurey, ProductWarehouseDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetProductWarehouseByIdQureyHandler> _logger;

        public GetProductWarehouseByIdQureyHandler(IUnitOfWork unitOfWork, ILogger<GetProductWarehouseByIdQureyHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ProductWarehouseDto> Handle(GetProductWarehouseByIdQurey request, CancellationToken cancellationToken)
        {
            var productWarehouse = await _unitOfWork.Repository<ProductWarehouse>()
                .Query(x => x.Id == request.Id)
                .AsNoTracking()
                .Select(ProductWarehouseDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (productWarehouse == null)
            {
                _logger.LogError("the ProductWarehouse with id {Id} is not found", request.Id);
                throw new NotFoundException($"the ProductWarehouse with id {request.Id} is not found");
            }

            return productWarehouse;
        }
    }
}
