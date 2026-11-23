using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ExitPermits.Commands.UpdateExitPermit
{
    public class UpdateExitPermitCommandHandler : IQueryHandler<UpdateExitPermitCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateExitPermitCommandHandler> _logger;

        public UpdateExitPermitCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateExitPermitCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateExitPermitCommand request, CancellationToken cancellationToken)
        {
            var oldEntity = await _unitOfWork.Repository<ExitPermit>()
                .Query(lr => lr.Id == request.Id)
                .FirstOrDefaultAsync();

            if (oldEntity is null)
            {
                _logger.LogError("ExitPermit With Id {Id} Not Found", request.Id);
                throw new NotFoundException("ExitPermit is not found");
            }

            if (_unitOfWork.Repository<ExitPermit>().Query().Any(x => x.Id != request.Id && x.ExitPermitDate == request.ExitPermitDate && x.EmployeeId == request.EmployeeId && x.Houers == request.Houers && x.Type == request.Type))
            {
                _logger.LogError("This exit permit already exists");
                throw new ArgumentException("This exit permit already exists");
            }

            UpdateExitPermitCommand.ToEntity(request, ref oldEntity);

            var (cycleStart, cycleEnd) = ExitPermitPolicy.GetCycle(oldEntity.ExitPermitDate);

            var hoursUsedInCycle = _unitOfWork.Repository<ExitPermit>().Query(e =>
                    e.EmployeeId == oldEntity.EmployeeId &&
                    e.Id != oldEntity.Id &&
                    e.ExitPermitDate >= cycleStart &&
                    e.ExitPermitDate <= cycleEnd)
                .Sum(e => e.Houers);

            oldEntity.Status = ExitPermitPolicy.GetStatus(hoursUsedInCycle, oldEntity.Houers);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to Update ExitPermit");
                throw new Exception("Failed to Update ExitPermit");
            }

            return true;
        }
    }
}
