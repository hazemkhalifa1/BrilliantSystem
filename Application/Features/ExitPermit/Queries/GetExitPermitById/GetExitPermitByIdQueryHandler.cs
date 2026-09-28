using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.ExitPermits.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ExitPermits.Queries.GetExitPermitById
{
    public class GetExitPermitByIdQueryHandler : IQueryHandler<GetExitPermitByIdQuery, ExitPermitDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetExitPermitByIdQueryHandler> _logger;

        public GetExitPermitByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetExitPermitByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<ExitPermitDto> Handle(GetExitPermitByIdQuery request, CancellationToken cancellationToken)
        {
            var ExitPermit = await _unitOfWork.Repository<ExitPermit>()
                .Query(lr => lr.Id == request.Id)
                .AsNoTracking()
                .Select(ExitPermitDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (ExitPermit == null)
            {
                _logger.LogWarning("ExitPermit with Id : {Id} NotFound", request.Id);
                throw new NotFoundException("ExitPermit Not Found");
            }

            return ExitPermit;
        }
    }
}
