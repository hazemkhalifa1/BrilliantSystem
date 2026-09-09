using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Accounts.Query.GetAccountBranch
{
    public class GetAccountBranchQueryHandler : IQueryHandler<GetAccountBranchQuery, List<AccountDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAccountBranchQueryHandler> _logger;

        public GetAccountBranchQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAccountBranchQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<List<AccountDto>> Handle(GetAccountBranchQuery request, CancellationToken cancellationToken)
        {
            var accounts = new List<AccountDto>();
            var account = await _unitOfWork.Repository<Account>().SingleOrDefaultAsync(a => a.Id == request.LeafId);
            if (account is null)
            {
                _logger.LogError("Leaf with id {LeafId} is not found", request.LeafId);
                throw new Exception($"Leaf with id {request.LeafId} is not found");
            }

            while (account is not null)
            {
                accounts.Add(new AccountDto
                {
                    Id = account.Id,
                    Name = account.Name,
                    Code = account.Code,
                    Level = account.Level,
                    IsLeaf = account.IsLeaf,
                    Type = account.Type
                });

                if (account.ParentAccountId is null)
                    break;

                account = await _unitOfWork.Repository<Account>().SingleOrDefaultAsync(a => a.Id == account.ParentAccountId);
            }

            return accounts;
        }
    }
}