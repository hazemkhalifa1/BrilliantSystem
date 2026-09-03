using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Queries.GetAllEmployeeHiringDocs
{
    public class GetAllEmployeeHiringDocsQueryHandler : IQueryHandler<GetAllEmployeeHiringDocsQuery, PagedResult<EmployeeHiringDocDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllEmployeeHiringDocsQueryHandler> _logger;

        public GetAllEmployeeHiringDocsQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllEmployeeHiringDocsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<EmployeeHiringDocDto>> Handle(GetAllEmployeeHiringDocsQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<EmployeeHiringDoc>()
                .Query(ehd =>
                    (request.EmployeeId == null || ehd.EmployeeId == request.EmployeeId) &&
                    ehd.Employee.Name.Contains(request.Search ?? string.Empty))
                .AsNoTracking();

            var totalCount = await query.CountAsync(cancellationToken);

            var employeeHiringDocs = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(EmployeeHiringDocDto.ToDto)
                .ToListAsync(cancellationToken);

            return new PagedResult<EmployeeHiringDocDto>
            {
                Items = employeeHiringDocs,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
