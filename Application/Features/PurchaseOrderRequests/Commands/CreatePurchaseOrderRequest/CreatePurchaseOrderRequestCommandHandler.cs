using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.PurchaseOrderRequests.Commands.CreatePurchaseOrderRequest
{
    public class CreatePurchaseOrderRequestCommandHandler : ICommandHandler<CreatePurchaseOrderRequestCommand, bool>
    {
        private readonly IRequestService _requestService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreatePurchaseOrderRequestCommandHandler> _logger;

        public CreatePurchaseOrderRequestCommandHandler(IRequestService requestService, ILogger<CreatePurchaseOrderRequestCommandHandler> logger, IUnitOfWork unitOfWork)
        {
            _requestService = requestService;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(CreatePurchaseOrderRequestCommand request, CancellationToken cancellationToken)
        {
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var workflow = await _unitOfWork.Repository<Workflow>()
                    .Query(w => w.RequestType == RequestType.PurchaseRequest)
                    .FirstOrDefaultAsync(cancellationToken);

                if (workflow is null)
                {
                    _logger.LogError("No workflow configured for Purchase Requests.");
                    throw new KeyNotFoundException("No workflow configured for Purchase Requests.");
                }

                if (request.Items.Count == 0)
                {
                    _logger.LogError("No items provided for the purchase order request.");
                    throw new InvalidOperationException("No items provided for the purchase order request.");
                }

                var requestId = await _requestService.AddRequestAsync(request.EmployeeId,
                                                                      workflow.Id,
                                                                      RequestType.PurchaseRequest,
                                                                      request.Description ?? "Purchase order request",
                                                                      cancellationToken);

                var order = new PurchaseOrder
                {
                    SupplierId = request.SupplierId,
                    ArrivedDate = request.ArrivedDate,
                    Status = PurchaseOrderStatus.Planned,
                    RequestId = requestId,
                    Amount = request.Items.Sum(i => i.Quantity * i.Price),
                    OrderItems = request.Items.Select(item => new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Price
                    }).ToList()
                };

                await _unitOfWork.Repository<PurchaseOrder>().AddAsync(order, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);
                await trans.CommitAsync(cancellationToken);
                return true;
            }
            catch (Exception ex)
            {
                await trans.RollbackAsync(cancellationToken);
                _logger.LogError(ex, "Error occurred while creating purchase order request.");
                return false;
            }
        }
    }
}