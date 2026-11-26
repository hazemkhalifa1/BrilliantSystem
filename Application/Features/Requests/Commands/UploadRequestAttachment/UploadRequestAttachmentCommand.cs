using BrilliantSystem.Application.Common;
using Microsoft.AspNetCore.Http;

namespace BrilliantSystem.Application.Features.Requests.Commands.UploadRequestAttachment
{
    /// <summary>
    /// Attaches a supporting document (PDF or image) to the workflow step that is
    /// currently awaiting approval, so the decision is documented.
    /// Returns the relative URL of the stored file.
    /// </summary>
    public record UploadRequestAttachmentCommand : ICommand<string>
    {
        public Guid RequestId { get; set; }

        public IFormFile File { get; set; } = null!;
    }
}
