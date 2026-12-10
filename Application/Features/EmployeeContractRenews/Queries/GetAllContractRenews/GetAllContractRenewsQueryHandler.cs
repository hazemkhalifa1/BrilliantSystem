using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.EmployeeContractRenews.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.EmployeeContractRenews.Queries.GetAllContractRenews
{
    public class GetAllContractRenewsQueryHandler : IQueryHandler<GetAllContractRenewsQuery, PagedResult<ContractRenewDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllContractRenewsQueryHandler> _logger;

        public GetAllContractRenewsQueryHandler(
            IUnitOfWork unitOfWork,
            ILogger<GetAllContractRenewsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<ContractRenewDto>> Handle(GetAllContractRenewsQuery request, CancellationToken cancellationToken)
        {
            var page = request.Page < 1 ? 1 : request.Page;
            var pageSize = request.PageSize is < 1 or > 500 ? 50 : request.PageSize;

            var query = _unitOfWork.Repository<ContractRenew>().Query();

            if (request.EmployeeId.HasValue && request.EmployeeId.Value != Guid.Empty)
                query = query.Where(cr => cr.EmployeeId == request.EmployeeId.Value);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim();
                query = query.Where(cr => cr.Employee.Name.Contains(search) || cr.Employee.EmployeeCode.ToString().Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var items = await query.AsNoTracking()
                .OrderByDescending(cr => cr.RenewDate)
                .ThenByDescending(cr => cr.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(ContractRenewDto.ToDto)
                .ToListAsync(cancellationToken);

            _logger.LogInformation("Loaded {Count} contract renew(s) (employee filter: {EmployeeId})",
                items.Count, request.EmployeeId);

            return new PagedResult<ContractRenewDto>
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = totalCount
            };
        }
    }
}
