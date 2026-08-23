using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.BankAccounts.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.BankAccounts.Queries.GetBankAccountById
{
    public class GetBankAccountByIdQueryHandler : IQueryHandler<GetBankAccountByIdQuery, BankAccountDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetBankAccountByIdQueryHandler> _logger;

        public GetBankAccountByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetBankAccountByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<BankAccountDto> Handle(GetBankAccountByIdQuery request, CancellationToken cancellationToken)
        {
            var bankAccount = await _unitOfWork.Repository<BankAccount>()
                .Query(ba => ba.Id == request.Id)
                .Select(BankAccountDto.FromEntity)
                .FirstOrDefaultAsync(cancellationToken);

            if (bankAccount == null)
            {
                _logger.LogError("Bank account with Id {Id} not found.", request.Id);
                throw new NotFoundException($"Bank account with Id {request.Id} not found.");
            }

            return bankAccount;
        }
    }
}