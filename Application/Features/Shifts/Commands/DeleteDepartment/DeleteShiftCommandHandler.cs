using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Shifts.Commands.DeleteShift
{
    public class DeleteShiftCommandHandler : IQueryHandler<DeleteShiftCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteShiftCommandHandler> _logger;

        public DeleteShiftCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteShiftCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteShiftCommand request, CancellationToken cancellationToken)
        {
            var Shift = await _unitOfWork.Repository<Shift>()
                .Query(d => d.Id == request.Id)
                .Include(d => d.ShiftPolicyies)
                .Include(d => d.ExceptionDays)
                .FirstAsync(cancellationToken);

            _unitOfWork.Repository<Shift>().Delete(Shift);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to delete Shift");
                throw new Exception("Failed to delete Shift");
            }

            return true;
        }
    }
}
