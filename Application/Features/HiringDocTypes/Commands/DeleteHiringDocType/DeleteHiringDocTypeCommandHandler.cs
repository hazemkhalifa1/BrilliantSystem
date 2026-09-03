using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Commands.DeleteHiringDocType
{
    public class DeleteHiringDocTypeCommandHandler : IQueryHandler<DeleteHiringDocTypeCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteHiringDocTypeCommandHandler> _logger;

        public DeleteHiringDocTypeCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteHiringDocTypeCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteHiringDocTypeCommand request, CancellationToken cancellationToken)
        {
            var hiringDocType = await _unitOfWork.Repository<HiringDocType>()
                .Query(h => h.Id == request.Id)
                .Include(h => h.HiringDocs)
                .FirstOrDefaultAsync(cancellationToken);

            if (hiringDocType is null)
            {
                _logger.LogError("HiringDocType With Id {Id} Not Found", request.Id);
                throw new NotFoundException("HiringDocType is not found");
            }

            _unitOfWork.Repository<HiringDocType>().Delete(hiringDocType);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to delete HiringDocType");
                throw new Exception("Failed to delete HiringDocType");
            }

            return true;
        }
    }
}
