using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Suppliers.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Suppliers.Queries.GetSupplierById
{
    public class GetSupplierByIdQueryHandler : IQueryHandler<GetSupplierByIdQuery, SupplierDetalisDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetSupplierByIdQueryHandler> _logger;

        public GetSupplierByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetSupplierByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<SupplierDetalisDto> Handle(GetSupplierByIdQuery request, CancellationToken cancellationToken)
        {
            var supplier = await _unitOfWork.Repository<Supplier>()
                .Query(s => s.Id == request.Id)
                .Include(s => s.PurchaseOrders)
                .Select(SupplierDetalisDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (supplier is null)
            {
                _logger.LogError("Supplier with id : {Id} not found", request.Id);
                throw new NotFoundException($"Supplier with id : {request.Id} not found");
            }

            return supplier;
        }
    }
}
