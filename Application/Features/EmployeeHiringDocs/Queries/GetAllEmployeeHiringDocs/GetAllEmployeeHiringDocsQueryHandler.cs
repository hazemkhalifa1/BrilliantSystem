using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Queries.GetAllEmployeeHiringDocs
{
    public class GetAllEmployeeHiringDocsQueryHandler : IQueryHandler<GetAllEmployeeHiringDocsQuery, List<EmployeeHiringDocDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllEmployeeHiringDocsQueryHandler> _logger;

        public GetAllEmployeeHiringDocsQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllEmployeeHiringDocsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<EmployeeHiringDocDto>> Handle(GetAllEmployeeHiringDocsQuery request, CancellationToken cancellationToken)
        {
            var employeeHiringDocs = await _unitOfWork.Repository<EmployeeHiringDoc>()
                .Query(ehd => ehd.Employee.Name.Contains(request.Search ?? string.Empty))
                .AsNoTracking()
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(EmployeeHiringDocDto.ToDto)
                .ToListAsync(cancellationToken);

            return employeeHiringDocs;
        }
    }
}
