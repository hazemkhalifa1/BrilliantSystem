using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Banks.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Banks.Queries.GetAllBanks
{
    public class GetAllBanksQueryHandler : IQueryHandler<GetAllBanksQuery, IReadOnlyList<BankDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllBanksQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<BankDto>> Handle(GetAllBanksQuery request, CancellationToken cancellationToken)
        {
            var bankDtos = await _unitOfWork.Repository<Bank>()
                .Query(b => b.Name.Contains(request.Search ?? string.Empty))
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(BankDto.FromEntity)
                .ToListAsync(cancellationToken);

            return bankDtos;
        }
    }
}