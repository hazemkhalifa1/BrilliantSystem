using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Banks.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Banks.Queries.GetAllBanks
{
    public class GetAllBanksQueryHandler : IQueryHandler<GetAllBanksQuery, PagedResult<BankDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllBanksQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<BankDto>> Handle(GetAllBanksQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<Bank>()
                .Query(b => b.Name.Contains(request.Search ?? string.Empty));

            var totalCount = await query.CountAsync(cancellationToken);

            var bankDtos = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(BankDto.FromEntity)
                .ToListAsync(cancellationToken);

            return new PagedResult<BankDto>
            {
                Items = bankDtos,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
