using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ExitPermits.Commands.DeleteExitPermit
{
    public class DeleteExitPermitCommandHandler : IQueryHandler<DeleteExitPermitCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteExitPermitCommandHandler> _logger;

        public DeleteExitPermitCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteExitPermitCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteExitPermitCommand request, CancellationToken cancellationToken)
        {
            var ExitPermit = await _unitOfWork.Repository<ExitPermit>()
                .Query(lr => lr.Id == request.Id)
                .FirstAsync(cancellationToken);

            if (ExitPermit is null)
            {
                _logger.LogError("ExitPermit With Id {Id} Not Found", request.Id);
                throw new NotFoundException("ExitPermit is not found");
            }

            _unitOfWork.Repository<ExitPermit>().Delete(ExitPermit);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to delete ExitPermit");
                throw new Exception("Failed to delete ExitPermit");
            }

            return true;
        }
    }
}
