using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.CashTransactions.Queries.GetCashTransactionById
{
    public class GetCashTransactionByIdQueryHandler : IQueryHandler<GetCashTransactionByIdQuery, CashTransactionDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetCashTransactionByIdQueryHandler> _logger;

        public GetCashTransactionByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetCashTransactionByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<CashTransactionDto> Handle(GetCashTransactionByIdQuery request, CancellationToken cancellationToken)
        {
            var transactionDto = await _unitOfWork.Repository<CashTransaction>()
                .Query(ct => ct.Id == request.Id)
                .Include(ct => ct.Cash)
                .Include(ct => ct.Account)
                .Select(CashTransactionDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (transactionDto is null)
            {
                _logger.LogError("Cash Transaction with Id {Id} not found.", request.Id);
                throw new NotFoundException($"Cash Transaction with Id {request.Id} not found.");
            }

            return transactionDto;
        }
    }
}
