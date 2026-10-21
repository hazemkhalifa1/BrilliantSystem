/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Advances.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Advances.Query.GetAdvancyById
{
    public class GetAdvanceByIdQueryHandler : IQueryHandler<GetAdvanceByIdQuery, AdvanceDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAdvanceByIdQueryHandler> _logger;

        public GetAdvanceByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAdvanceByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<AdvanceDto> Handle(GetAdvanceByIdQuery request, CancellationToken cancellationToken)
        {
            var advance = await _unitOfWork.Repository<Advance>()
                .Query(a =>
                    a.Id == request.Id)
                .Include(ct => ct.Cash)
                .Select(AdvanceDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (advance == null)
            {
                _logger.LogError("Advance with Id {Id} not found.", request.Id);
                throw new NotFoundException($"Advance with Id {request.Id} not found.");
            }

            return advance;
        }
    }
}

