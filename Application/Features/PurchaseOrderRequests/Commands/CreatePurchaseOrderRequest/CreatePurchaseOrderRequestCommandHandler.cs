using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Interfaces;
using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.PurchaseOrderRequests.Commands.CreatePurchaseOrderRequest
{
    public class CreatePurchaseOrderRequestCommandHandler : ICommandHandler<CreatePurchaseOrderRequestCommand, bool>
    {
        private readonly IRequestService _requestService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreatePurchaseOrderRequestCommandHandler> _logger;
        private readonly ISequenceService _sequenceService;
        private static readonly HashSet<string> AllowedExtensions =
    new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".png", ".jpg", ".jpeg", ".xlsx", ".xlsm", ".doc", ".docx", ".xls" };

        public CreatePurchaseOrderRequestCommandHandler(IRequestService requestService, ILogger<CreatePurchaseOrderRequestCommandHandler> logger, IUnitOfWork unitOfWork, ISequenceService sequenceService)
        {
            _requestService = requestService;
            _logger = logger;
            _unitOfWork = unitOfWork;
            _sequenceService = sequenceService;
        }

        public async Task<bool> Handle(CreatePurchaseOrderRequestCommand request, CancellationToken cancellationToken)
        {
            await using var trans = await _unitOfWork.StartTransactionAsync(cancellationToken);

            try
            {
                if (request.Items.Count == 0)
                {
                    _logger.LogError("No items provided for the purchase order request.");
                    throw new InvalidOperationException("No items provided for the purchase order request.");
                }

                var requestId = await _requestService.AddRequestAsync(request.EmployeeId,
                                                                      RequestType.PurchaseRequest,
                                                                      request.Description ?? "Purchase order request",
                                                                      cancellationToken);

                var order = new PurchaseOrder
                {
                    SupplierId = request.SupplierId,
                    ArrivedDate = request.ArrivedDate,
                    Status = PurchaseOrderStatus.Planned,
                    PurchaseOrderType = request.PurchaseOrderType,
                    Payment = request.Payment,
                    RequestId = requestId,
                    Amount = request.Items.Sum(i => i.Quantity * i.Price),
                    PurchaseOrderNum = await _sequenceService.NextAsync(ISequenceService.PurchaseOrder, cancellationToken),
                    OrderItems = request.Items.Select(item => new OrderItem
                    {
                        ProductId = item.ProductId,
                        Quantity = item.Quantity,
                        Price = item.Price
                    }).ToList()
                };

                if (request.File is not null)
                {
                    var originalName = Path.GetFileName(request.File.FileName);
                    var extension = Path.GetExtension(originalName);
                    if (!AllowedExtensions.Contains(extension))
                        throw new InvalidOperationException("Only PDF, PNG, JPG, JPEG, XLSX, XLSM, DOC, DOCX or XLS files are allowed.");
                    order.FilePath = DocumentSetting.UploadFile(request.File, "PurchaseOrders");
                }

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