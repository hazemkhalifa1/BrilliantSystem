using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Cashs.Dto;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Cashs.Queries.GetCashById
{
    public class GetCashByIdQueryHandler : IQueryHandler<GetCashByIdQuery, CashDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetCashByIdQueryHandler> _logger;

        public GetCashByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetCashByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<CashDto> Handle(GetCashByIdQuery request, CancellationToken cancellationToken)
        {
            var cash = await _unitOfWork.Repository<Cash>()
                .Query(c => c.Id == request.Id)
                .Include(c => c.MonetaryCategories)
                .Include(c => c.CashTransactions)
                .Include(c => c.Advances)
                .Select(CashDto.FromEntity)
                .FirstOrDefaultAsync(cancellationToken);

            if (cash is null)
            {
                _logger.LogError("Query with id : {Id} not found", request.Id);
                throw new NotFoundException($"Query with id : {request.Id} not found");
            }

            return cash;
        }
    }
}
