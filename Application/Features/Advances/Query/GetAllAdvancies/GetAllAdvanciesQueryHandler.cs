/*
 * تم تعطيل وحدة العهد (Advances) مؤقتاً — كود أصلي محفوظ للتفعيل لاحقاً
 */
using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Advances.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Advances.Query.GetAllAdvancies
{
    public class GetAllAdvanciesQueryHandler : IQueryHandler<GetAllAdvanciesQuery, List<AdvanceDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllAdvanciesQueryHandler> _logger;

        public GetAllAdvanciesQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllAdvanciesQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<AdvanceDto>> Handle(GetAllAdvanciesQuery request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.Search))
                request.Search = string.Empty;
            var advance = await _unitOfWork.Repository<Advance>()
                .Query(a =>
                    a.Id.ToString().Contains(request.Search) ||
                    a.CashId.ToString().Contains(request.Search) ||
                    a.Cash.Name.Contains(request.Search) ||
                    a.EmployeeName.Contains(request.Search) ||
                    a.AdvanceNum.ToString().Contains(request.Search))
                .Skip(request.PageSize * (request.Page - 1))
                .Take(request.PageSize)
                .Include(ct => ct.Cash)
                .Select(AdvanceDto.ToDto)
                .ToListAsync(cancellationToken);

            return advance;
        }
    }
}

