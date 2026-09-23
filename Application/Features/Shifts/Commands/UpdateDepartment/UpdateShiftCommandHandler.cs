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
                .FirstOrDefaultAsync(cancellationToken);

            if (oldEntity is null)
            {
                _logger.LogError("Shift With Id {Id} Not Found", request.Id);
                throw new NotFoundException("Shift is not found");
            }

            oldEntity.Name = request.Name;
            oldEntity.Start = request.Start;
            oldEntity.End = request.End;
            oldEntity.LateGracePeriod = request.LateGracePeriod;

            // Load existing policies for this shift (tracked)
            var existingPolicies = await _unitOfWork.Repository<ShiftPolicy>()
                .Query(p => p.ShiftId == oldEntity.Id)
                .ToListAsync(cancellationToken);

            var incoming = request.ShiftPolicyCommands ?? new List<UpdateShiftPolicyCommand>();
            var incomingIds = incoming.Where(p => p.Id.HasValue).Select(p => p.Id!.Value).ToHashSet();
            var existingIds = existingPolicies.Select(p => p.Id).ToHashSet();

            // 1) Ids to remove: existing not in incoming
            var idsToRemove = existingPolicies.Where(p => !incomingIds.Contains(p.Id)).ToList();
            foreach (var r in idsToRemove)
                _unitOfWork.Repository<ShiftPolicy>().Delete(r);

            // 2) Ids to update: incoming that matches existing
            var toUpdate = incoming.Where(p => p.Id.HasValue && existingIds.Contains(p.Id.Value)).ToList();
            foreach (var upd in toUpdate)
            {
                var entity = existingPolicies.First(p => p.Id == upd.Id!.Value);
                entity.StartedFrom = upd.StartedFrom;
                entity.PeriodInMinutes = upd.PeriodInMinutes;
                entity.ValueInMinutes = upd.ValueInMinutes;
                _unitOfWork.Repository<ShiftPolicy>().Update(entity);
            }

            // 3) To add: incoming without Id or Id not in existing (new)
            var toAdd = incoming.Where(p => !p.Id.HasValue || !existingIds.Contains(p.Id.Value)).ToList();
            foreach (var add in toAdd)
            {
                await _unitOfWork.Repository<ShiftPolicy>().AddAsync(new ShiftPolicy
                {
                    ShiftId = oldEntity.Id,
                    StartedFrom = add.StartedFrom,
                    PeriodInMinutes = add.PeriodInMinutes,
                    ValueInMinutes = add.ValueInMinutes
                }, cancellationToken);
            }

            _unitOfWork.Repository<Shift>().Update(oldEntity);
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
