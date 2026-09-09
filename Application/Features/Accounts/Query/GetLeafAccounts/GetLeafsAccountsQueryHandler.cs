using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Accounts.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Accounts.Query.GetLeafAccounts
{
    public class GetLeafAccountsQueryHandler : IQueryHandler<GetLeafAccountsQuery, List<LeafAccountsDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetLeafAccountsQueryHandler> _logger;

        public GetLeafAccountsQueryHandler(IUnitOfWork unitOfWork, ILogger<GetLeafAccountsQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<LeafAccountsDto>> Handle(GetLeafAccountsQuery request, CancellationToken cancellationToken)
        {
            try
            {
                var leafAccounts = await _unitOfWork.Repository<Account>()
                    .GetAsync(a => a.IsLeaf, cancellationToken);

                var parentsIds = leafAccounts.Select(a => a.ParentAccountId).Distinct().ToList();

                var parentAccounts = await _unitOfWork.Repository<Account>()
                    .GetAsync(a => parentsIds.Contains(a.Id), cancellationToken);

                var leafAccountsDto = leafAccounts.Select(leaf => new LeafAccountsDto
                {
                    Id = leaf.Id,
                    Code = leaf.Code,
                    Name = leaf.Name,
                    ParentName = parentAccounts.FirstOrDefault(parent => parent.Id == leaf.ParentAccountId)?.Name ?? string.Empty,
                    Level = leaf.Level,
                    IsLeaf = leaf.IsLeaf,
                    Type = leaf.Type
                }).ToList();

                return leafAccountsDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while retrieving leaf accounts.");
                throw;
            }
        }

    }
}
