using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Banks.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Banks.Queries.GetBankById
{
    public class GetBankByIdQueryHandler : IQueryHandler<GetBankByIdQuery, BankDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetBankByIdQueryHandler> _logger;

        public GetBankByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetBankByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<BankDto> Handle(GetBankByIdQuery request, CancellationToken cancellationToken)
        {
            var bank = await _unitOfWork.Repository<Bank>()
                .Query(b => b.Id == request.Id)
                .Select(BankDto.FromEntity)
                .FirstOrDefaultAsync(cancellationToken);

            if (bank == null)
            {
                _logger.LogError("Bank with Id {Id} not found.", request.Id);
                throw new NotFoundException($"Bank with Id {request.Id} not found.");
            }

            return bank;
        }
    }
}