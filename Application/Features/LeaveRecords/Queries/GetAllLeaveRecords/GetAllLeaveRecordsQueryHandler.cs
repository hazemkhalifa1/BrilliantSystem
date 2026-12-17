using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.LeaveRecords.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.LeaveRecords.Queries.GetAllLeaveRecords
{
    public class GetAllLeaveRecordsQueryHandler : IQueryHandler<GetAllLeaveRecordsQuery, PagedResult<LeaveRecordDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllLeaveRecordsQueryHandler> _logger;

        public GetAllLeaveRecordsQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllLeaveRecordsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<LeaveRecordDto>> Handle(GetAllLeaveRecordsQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<LeaveRecord>().Query();
            if (Guid.TryParse(request.Search, out var employeeId))
                query = query.Where(lr => lr.EmployeeId == employeeId);
            else if (!string.IsNullOrEmpty(request.Search))
                query = query.Where(lr => lr.Employee.Name.Contains(request.Search));

            if (request.DateSearch is not null)
                query = query.Where(lr => lr.LeaveDate <= request.DateSearch && lr.ToDate >= request.DateSearch);

            if (request.EmployeeType.HasValue)
                query = query.Where(lr => lr.Employee.EmployeeType == request.EmployeeType.Value);

            var totalCount = await query.CountAsync(cancellationToken);

            var leaveRecords = await query.AsNoTracking()
               .OrderByDescending(lr => lr.LeaveDate)
               .Skip((request.Page - 1) * request.PageSize)
               .Take(request.PageSize)
               .Select(LeaveRecordDto.ToDto)
               .ToListAsync(cancellationToken);

            return new PagedResult<LeaveRecordDto>
            {
                Items = leaveRecords,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
