using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Cashs.Dto;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Cashs.Queries.GetAllCashs
{
    public class GetAllCashsQueryHandler : IQueryHandler<GetAllCashsQuery, List<CashDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllCashsQueryHandler> _logger;

        public GetAllCashsQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllCashsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<CashDto>> Handle(GetAllCashsQuery request, CancellationToken cancellationToken)
        {
            var cashs = await _unitOfWork.Repository<Cash>()
                .Query(c => c.Name.Contains(request.Search ?? ""))
                .AsNoTracking()
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(CashDto.FromEntity)
                .ToListAsync(cancellationToken);

            return cashs;
        }
    }
}
