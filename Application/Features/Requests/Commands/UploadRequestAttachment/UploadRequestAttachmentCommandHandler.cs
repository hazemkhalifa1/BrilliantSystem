using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Net;

namespace BrilliantSystem.Application.Features.Requests.Commands.UploadRequestAttachment
{
    public class UploadRequestAttachmentCommandHandler : ICommandHandler<UploadRequestAttachmentCommand, string>
    {
        private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB

        private static readonly HashSet<string> AllowedExtensions =
            new(StringComparer.OrdinalIgnoreCase) { ".pdf", ".png", ".jpg", ".jpeg", ".xlsx", ".xlsm", ".doc", ".docx", ".xls" };

        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UploadRequestAttachmentCommandHandler> _logger;

        public UploadRequestAttachmentCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<UploadRequestAttachmentCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<string> Handle(UploadRequestAttachmentCommand request, CancellationToken cancellationToken)
        {
            var file = request.File;
            if (file is null || file.Length <= 0)
                throw BadRequest("No file was provided.");

            var originalName = Path.GetFileName(file.FileName);
            var extension = Path.GetExtension(originalName);
            if (!AllowedExtensions.Contains(extension))
                throw BadRequest("Only PDF, PNG, JPG, JPEG, XLSX, XLSM, DOC, DOCX or XLS files are allowed.");

            if (file.Length > MaxFileSize)
                throw BadRequest("The file must be 10 MB or smaller.");

            var entity = await _unitOfWork.Repository<Request>()
                .Query(r => r.Id == request.RequestId)
                .Include(r => r.WorkflowInstance)
                .ThenInclude(w => w.Steps)
                .FirstOrDefaultAsync(cancellationToken);

            if (entity is null)
                throw new NotFoundException($"Request not found for ID: {request.RequestId}");

            var currentStep = entity.WorkflowInstance?.Steps
                .FirstOrDefault(s => s.Status == WorkflowInstanceStepStatus.InProgress);

            if (currentStep is null)
                throw BadRequest("There is no workflow step awaiting a decision on this request.");

            var root = Path.Combine(Directory.GetCurrentDirectory(), "uploads", "request-attachments");
            Directory.CreateDirectory(root);

            var storedName = $"{Guid.NewGuid():N}{extension.ToLowerInvariant()}";
            var fullPath = Path.Combine(root, storedName);

            await using (var stream = new FileStream(fullPath, FileMode.Create))
                await file.CopyToAsync(stream, cancellationToken);

            // Keep only the last file per step: drop the previous one from disk.
            if (!string.IsNullOrWhiteSpace(currentStep.AttachmentUrl))
            {
                try
                {
                    var previous = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        currentStep.AttachmentUrl.Replace('/', Path.DirectorySeparatorChar));
                    if (File.Exists(previous)) File.Delete(previous);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Could not delete the previous attachment for request {RequestId}.", request.RequestId);
                }
            }

            currentStep.AttachmentUrl = $"uploads/request-attachments/{storedName}";
            currentStep.AttachmentFileName = originalName;
            _unitOfWork.Repository<WorkflowInstanceStep>().Update(currentStep);
            await _unitOfWork.CompleteAsync(cancellationToken);

            _logger.LogInformation("Request {RequestId}: attachment {File} stored on step {StepId}.",
                request.RequestId, storedName, currentStep.Id);

            return currentStep.AttachmentUrl;
        }

        private static ApiValidationExceptionResponse BadRequest(string message)
            => new(HttpStatusCode.BadRequest, null, message);
    }
}
