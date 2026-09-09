using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Shifts.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Shifts.Commands.CreateShift
{
    public class CreateShiftCommandHandler : IQueryHandler<CreateShiftCommand, ShiftDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateShiftCommandHandler> _logger;

        public CreateShiftCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateShiftCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ShiftDto> Handle(CreateShiftCommand request, CancellationToken cancellationToken)
        {
            var entity = CreateShiftCommand.ToEntity(request);

            await _unitOfWork.Repository<Shift>().AddAsync(entity, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating Shift Failed");
                throw new Exception("Failed to create Shift");
            }

            return ShiftDto.ToDto.Compile()(entity);
        }
    }
}
