using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BankAccounts.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.BankAccounts.Queries.GetAllBankAccounts
{
    public class GetAllBankAccountsQueryHandler : IQueryHandler<GetAllBankAccountsQuery, PagedResult<BankAccountDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllBankAccountsQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<PagedResult<BankAccountDto>> Handle(GetAllBankAccountsQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<BankAccount>()
                .Query(ba => ba.Name.Contains(request.Search ?? string.Empty));

            if (request.BankId.HasValue)
                query = query.Where(ba => ba.BankId == request.BankId);

            var totalCount = await query.CountAsync(cancellationToken);

            var bankAccountDtos = await query
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .OrderBy(ba => ba.Name)
                .Select(BankAccountDto.FromEntity)
                .ToListAsync(cancellationToken);

            return new PagedResult<BankAccountDto>
            {
                Items = bankAccountDtos,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }
    }
}
