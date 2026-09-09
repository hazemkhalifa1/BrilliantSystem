using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Shifts.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Shifts.Commands.UpdateShift
{
    public class UpdateShiftCommandHandler : IQueryHandler<UpdateShiftCommand, ShiftDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateShiftCommandHandler> _logger;

        public UpdateShiftCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateShiftCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ShiftDto> Handle(UpdateShiftCommand request, CancellationToken cancellationToken)
        {
            var oldEntity = await _unitOfWork.Repository<Shift>()
                .Query(d => d.Id == request.Id)
                .FirstOrDefaultAsync();

            if (oldEntity is null)
            {
                _logger.LogError("Shift With Id {Id} Not Found", request.Id);
                throw new NotFoundException("Shift is not found");
            }

            UpdateShiftCommand.ToEntity(request, ref oldEntity);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to Update Shift");
                throw new Exception("Failed to Update Shift");
            }

            return ShiftDto.ToDto.Compile()(oldEntity);
        }
    }
}
