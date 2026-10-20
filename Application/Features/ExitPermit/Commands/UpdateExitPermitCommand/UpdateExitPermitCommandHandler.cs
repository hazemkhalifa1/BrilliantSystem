using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.ExitPermits.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ExitPermits.Commands.UpdateExitPermit
{
    public class UpdateExitPermitCommandHandler : IQueryHandler<UpdateExitPermitCommand, ExitPermitDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateExitPermitCommandHandler> _logger;

        public UpdateExitPermitCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateExitPermitCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ExitPermitDto> Handle(UpdateExitPermitCommand request, CancellationToken cancellationToken)
        {
            var oldEntity = await _unitOfWork.Repository<ExitPermit>()
                .Query(lr => lr.Id == request.Id)
                .FirstOrDefaultAsync();

            if (oldEntity is null)
            {
                _logger.LogError("ExitPermit With Id {Id} Not Found", request.Id);
                throw new NotFoundException("ExitPermit is not found");
            }


            if (_unitOfWork.Repository<ExitPermit>().Query().Any(x => x.ExitPermitDate == oldEntity.ExitPermitDate && x.EmployeeId == oldEntity.EmployeeId && x.Houers == oldEntity.Houers && x.Type == oldEntity.Type))
            {
                _logger.LogError("This exit permit already exists");
                throw new ArgumentException("This exit permit already exists");
            }

            UpdateExitPermitCommand.ToEntity(request, ref oldEntity);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to Update ExitPermit");
                throw new Exception("Failed to Update ExitPermit");
            }

            return ExitPermitDto.ToDto.Compile()(oldEntity);
        }
    }
}
