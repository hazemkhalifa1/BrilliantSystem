using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Shifts.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Shifts.Queries.GetShiftsById
{
    public class GetShiftsByIdQueryHandler : IQueryHandler<GetShiftsByIdQuery, ShiftDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetShiftsByIdQueryHandler> _logger;

        public GetShiftsByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetShiftsByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ShiftDto> Handle(GetShiftsByIdQuery request, CancellationToken cancellationToken)
        {
            var Shift = await _unitOfWork.Repository<Shift>()
                .Query(d => d.Id == request.Id)
                .Select(ShiftDto.ToDto)
                .AsNoTracking()
                .FirstOrDefaultAsync(cancellationToken);

            if (Shift is null)
            {
                _logger.LogError("The Shift with id {Id} is not found", request.Id);
                throw new NotFoundException($"The Shift with id {request.Id} is not found");
            }

            return Shift;
        }
    }
}
