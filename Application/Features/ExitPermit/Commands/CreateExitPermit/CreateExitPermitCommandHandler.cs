using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ExitPermits.Dtos;
using BrilliantSystem.Domain.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ExitPermits.Commands.CreateExitPermit
{
    public class CreateExitPermitCommandHandler : IQueryHandler<CreateExitPermitCommand, ExitPermitDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateExitPermitCommandHandler> _logger;

        public CreateExitPermitCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateExitPermitCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ExitPermitDto> Handle(CreateExitPermitCommand request, CancellationToken cancellationToken)
        {
            var entity = CreateExitPermitCommand.ToEntity(request);

            if (_unitOfWork.Repository<ExitPermit>().Query().Any(x => x.ExitPermitDate == entity.ExitPermitDate && x.EmployeeId == entity.EmployeeId && x.Houers == entity.Houers && x.Type == entity.Type))
            {
                _logger.LogError("This exit permit already exists");
                throw new ArgumentException("This exit permit already exists");
            }

            var (cycleStart, cycleEnd) = ExitPermitPolicy.GetCycle(entity.ExitPermitDate);

            var hoursUsedInCycle = _unitOfWork.Repository<ExitPermit>().Query(e =>
                    e.EmployeeId == entity.EmployeeId &&
                    e.ExitPermitDate >= cycleStart &&
                    e.ExitPermitDate <= cycleEnd)
                .Sum(e => e.Houers);

            entity.Status = ExitPermitPolicy.GetStatus(hoursUsedInCycle, entity.Houers);

            await _unitOfWork.Repository<ExitPermit>().AddAsync(entity, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating ExitPermit Failed");
                throw new Exception("Failed to create ExitPermit");
            }

            return ExitPermitDto.FromEntity(entity);
        }
    }
}
