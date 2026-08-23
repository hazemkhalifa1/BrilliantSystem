using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.HiringDocs.Commands.DeleteHiringDoc
{
    public class DeleteHiringDocCommandHandler : IQueryHandler<DeleteHiringDocCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteHiringDocCommandHandler> _logger;

        public DeleteHiringDocCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteHiringDocCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteHiringDocCommand request, CancellationToken cancellationToken)
        {
            var hiringDoc = await _unitOfWork.Repository<HiringDoc>()
                .Query(h => h.Id == request.Id)
                .FirstAsync(cancellationToken);

            if (hiringDoc is null)
            {
                _logger.LogError("HiringDoc With Id {Id} Not Found", request.Id);
                throw new NotFoundException("HiringDoc is not found");
            }

            _unitOfWork.Repository<HiringDoc>().Delete(hiringDoc);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to delete HiringDoc");
                throw new Exception("Failed to delete HiringDoc");
            }

            return true;
        }
    }
}
