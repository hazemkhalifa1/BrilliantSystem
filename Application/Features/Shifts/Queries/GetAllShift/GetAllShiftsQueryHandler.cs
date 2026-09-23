using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Shifts.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Shifts.Queries.GetAllShift
{
    public class GetAllShiftsQueryHandler : IQueryHandler<GetAllShiftsQuery, PagedResult<ShiftDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public GetAllShiftsQueryHandler(IUnitOfWork unitOfWork, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<ShiftDto>> Handle(GetAllShiftsQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<Shift>().Query();

            if (!string.IsNullOrEmpty(request.Search))
                query = query.Where(d => d.Name.Contains(request.Search.Trim()));

            var totalCount = await query.CountAsync(cancellationToken);

            var Shifts = await query.Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(ShiftDto.ToDto)
                .AsNoTracking()
                .ToListAsync(cancellationToken);

            return new PagedResult<ShiftDto>
            {
                Items = Shifts,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
