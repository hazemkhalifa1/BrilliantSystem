using BrilliantSystem.Application.Common;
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


        public CreateReleaseOrderRequestCommandHandler(IRequestService requestService, ILogger<CreateReleaseOrderRequestCommandHandler> logger, IUnitOfWork unitOfWork)
        {
            _requestService = requestService;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(CreateReleaseOrderRequestCommand request, CancellationToken cancellationToken)
        {
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);
            try
            {
                var workflow = await _unitOfWork.Repository<Workflow>()
                    .Query(w => w.RequestType == RequestType.ReleaseOrderRequest)
                    .FirstOrDefaultAsync(cancellationToken);

                if (workflow is null)
                {
                    _logger.LogError("No workflow configured for Release Order Requests.");
                    throw new KeyNotFoundException("No workflow configured for Release Order Requests.");
                }

                var requestId = await _requestService.AddRequestAsync(request.EmployeeId, workflow.Id, RequestType.ReleaseOrderRequest, request.Description, cancellationToken);

                var releaseOrder = new ReleaseOrder
                {
                    ReleaseDate = request.ReleaseDate,
                    CustomerId = request.CustomerId,
                    RequestId = requestId,
                    OrderItems = request.AddOrderItemDtos.Select(item => new ReleaseOrderItem
                    {
                        ProductId = item.ProductId,
                        WarehouseId = item.WarehouseId,
                        Quantity = item.Quantity,
                        Price = item.Price
                    }).ToList()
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