using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.ExitPermits.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.ExitPermits.Queries.GetAllExitPermits
{
    public class GetAllExitPermitsQueryHandler : IQueryHandler<GetAllExitPermitsQuery, PagedResult<ExitPermitDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllExitPermitsQueryHandler> _logger;

        public GetAllExitPermitsQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllExitPermitsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<ExitPermitDto>> Handle(GetAllExitPermitsQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<ExitPermit>().Query();
            if (request.EmployeeId is not null)
                query = query.Where(lr => lr.EmployeeId == request.EmployeeId);
            if (!string.IsNullOrEmpty(request.Search))
                query = query.Where(lr => lr.Employee.Name.Contains(request.Search));

            if (request.From is not null)
                query = query.Where(lr => lr.ExitPermitDate >= request.From);

            if (request.To is not null)
                query = query.Where(lr => lr.ExitPermitDate <= request.To);

            if (request.EmployeeType.HasValue)
                query = query.Where(lr => lr.Employee.EmployeeType == request.EmployeeType.Value);

            var totalCount = await query.CountAsync(cancellationToken);

            var ExitPermits = await query.AsNoTracking()
                .OrderByDescending(e => e.ExitPermitDate)
               .Skip((request.Page - 1) * request.PageSize)
               .Take(request.PageSize)
               .Select(ExitPermitDto.ToDto)
               .ToListAsync(cancellationToken);

            return new PagedResult<ExitPermitDto>
            {
                Items = ExitPermits,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
