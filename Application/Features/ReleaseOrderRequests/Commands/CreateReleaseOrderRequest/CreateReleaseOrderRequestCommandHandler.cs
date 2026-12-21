using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ReleaseOrderRequests.Commands.CreateReleaseOrderRequest
{
    public class CreateReleaseOrderRequestCommandHandler : ICommandHandler<CreateReleaseOrderRequestCommand, bool>
    {
        private readonly IRequestService _requestService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateReleaseOrderRequestCommandHandler> _logger;
        private readonly ISequenceService _sequenceService;


        public CreateReleaseOrderRequestCommandHandler(IRequestService requestService, ILogger<CreateReleaseOrderRequestCommandHandler> logger, IUnitOfWork unitOfWork, ISequenceService sequenceService)
        {
            _requestService = requestService;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _sequenceService = sequenceService;
        }

        public async Task<bool> Handle(CreateReleaseOrderRequestCommand request, CancellationToken cancellationToken)
        {
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var requestedItems = request.AddOrderItemDtos
                    .GroupBy(i => (i.WarehouseId, i.ProductId))
                    .Select(g => new
                    {
                        g.Key.WarehouseId,
                        g.Key.ProductId,
                        TotalQuantity = g.Sum(x => x.Quantity)
                    })
                    .ToList();

                var warehouseIds = requestedItems.Select(x => x.WarehouseId).Distinct().ToList();
                var productIds = requestedItems.Select(x => x.ProductId).Distinct().ToList();


                var stocks = await _unitOfWork.Repository<ProductWarehouse>()
                    .Query()
                    .Where(s => warehouseIds.Contains(s.WarehouseId) && productIds.Contains(s.ProductId))
                    .Select(s => new
                    {
                        s.WarehouseId,
                        s.ProductId,
                        s.Stock,
                        WarehouseName = s.Warehouse.Name,
                        ProductName = s.Product.Name
                    })
                    .ToListAsync(cancellationToken);

                var stockDict = stocks.ToDictionary(s => (s.WarehouseId, s.ProductId));

                var errors = new List<ValidationError>();

                foreach (var item in requestedItems)
                {
                    if (!stockDict.TryGetValue((item.WarehouseId, item.ProductId), out var stock))
                    {
                        errors.Add(
                            new ValidationError
                            {
                                ErrorMessage = $" Product with id : {item.ProductId} not found in warehouse id : {item.WarehouseId}.",
                                PropertyName = "Product"
                            });
                        continue;
                    }

                    if (stock.Stock < item.TotalQuantity)
                    {
                        errors.Add(
                            new ValidationError
                            {
                                ErrorMessage = $"The requested quantity of '{stock.ProductName}' is not available in warehouse '{stock.WarehouseName}' (Available: {stock.Stock}, Requested: {item.TotalQuantity}).",
                                PropertyName = stock.ProductName
                            });
                    }
                }

                if (errors.Any())
                    throw new ApiValidationExceptionResponse(System.Net.HttpStatusCode.BadRequest, errors);


                var requestId = await _requestService.AddRequestAsync(request.EmployeeId, RequestType.ReleaseOrderRequest, request.Description, cancellationToken);

                var releaseOrder = new ReleaseOrder
                {
                    ReleaseDate = request.ReleaseDate,
                    ProjectId = request.ProjectId,
                    RequestId = requestId,
                    OrderItems = request.AddOrderItemDtos.Select(item => new ReleaseOrderItem
                    {
                        ProductId = item.ProductId,
                        WarehouseId = item.WarehouseId,
                        Quantity = item.Quantity,
                        Price = item.Price
                    }).ToList(),
                    ReleaseOrderNum = await _sequenceService.NextAsync(ISequenceService.ReleaseOrder, cancellationToken)
                };

                await _unitOfWork.Repository<ReleaseOrder>().AddAsync(releaseOrder, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await trans.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Error occurred while creating release order request.");
                throw;
            }
        }
    }
}