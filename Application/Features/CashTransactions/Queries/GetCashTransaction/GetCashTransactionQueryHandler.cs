using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.CashTransactions.Queries.GetCashTransaction
{
    public class GetCashTransactionQueryHandler : IQueryHandler<GetCashTransactionQuery, List<CashTransactionDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetCashTransactionQueryHandler> _logger;

        public GetCashTransactionQueryHandler(IUnitOfWork unitOfWork, ILogger<GetCashTransactionQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<CashTransactionDto>> Handle(GetCashTransactionQuery request, CancellationToken cancellationToken)
        {
            var cashTransactionDtos = await _unitOfWork.Repository<CashTransaction>()
                .Query(ct =>
                    ct.Id == Guid.Parse(request.Search) ||
                    ct.CashId == Guid.Parse(request.Search) ||
                    ct.AccountId == Guid.Parse(request.Search) ||
                    ct.Account.Name == request.Search ||
                    ct.Cash.Name == request.Search)
                .OrderByDescending(ct => ct.Date)
                .Skip(request.PageSize * (request.Page - 1))
                .Take(request.PageSize)
                .Include(ct => ct.Cash)
                .Include(ct => ct.Account)
                .Select(CashTransactionDto.ToDto)
                .ToListAsync(cancellationToken);

            return cashTransactionDtos;
        }
    }
}
