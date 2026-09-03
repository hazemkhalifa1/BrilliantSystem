using BrilliantSystem.Application.Common.Dtos;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Services.Accounts
{
    public class AccountService : IAccountService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger _logger;

        public AccountService(IUnitOfWork unitOfWork, ILogger logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Guid> CreateAccountAsync(int pearntCode, string accountName, int level, bool isLeaf, AccountType type, CancellationToken cancellationToken, Guid? parentId = null)
        {
            var pearnt = parentId is Guid pid
                ? await _unitOfWork.Repository<Account>().Query(a => a.Id == pid).FirstOrDefaultAsync(cancellationToken)
                : await _unitOfWork.Repository<Account>().Query(a => a.Code == pearntCode).FirstOrDefaultAsync(cancellationToken);

            if (pearnt is null)
            {
                _logger.LogError("pearnt branch is not found");
                throw new Exception("pearnt branch is not found");
            }

            var leafSeq = await _unitOfWork.Repository<Account>().Query(a => a.PearntAccountId == pearnt.Id).OrderByDescending(x => x.Code).Select(x => x.Code).FirstOrDefaultAsync(cancellationToken);

            var id = Guid.NewGuid();

            if (pearnt.IsLeaf)
            {
                pearnt.IsLeaf = false;
                leafSeq = pearnt.Code;
            }

            if (level <= 0)
            {
                level = pearnt.Level + 1;
            }

            var newAcc = new Account
            {
                Id = id,
                Name = accountName,
                Level = level,
                IsLeaf = isLeaf,
                Code = leafSeq + (int)(Math.Pow(10, (level - 1))),
                PearntAccountId = pearnt.Id,
                Type = type
            };

            await _unitOfWork.Repository<Account>().AddAsync(newAcc);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to create {accountName} account", accountName);
                throw new Exception($"Failed to create {accountName} account");
            }
            return id;
        }

        public async Task<List<AccountDto>> GetAccountBranch(Guid LeafId, CancellationToken cancellationToken)
        {
            var accounts = new List<AccountDto>();
            var account = await _unitOfWork.Repository<Account>().SingleOrDefaultAsync(a => a.Id == LeafId);
            if (account is null)
            {
                _logger.LogError("Leaf with id {LeafId} is not found", LeafId);
                throw new Exception($"Leaf with id {LeafId} is not found");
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
                if (account.PearntAccountId is null)
                    break;
                account = await _unitOfWork.Repository<Account>().SingleOrDefaultAsync(a => a.Id == account.PearntAccountId);
            }
            return accounts;
        }

        public async Task<List<AccountDto>> GetChartAsync(Guid? rootId, CancellationToken cancellationToken)
        {
            var accounts = await _unitOfWork.Repository<Account>().GetAllAsync(cancellationToken);

            var map = accounts.ToDictionary(
                a => a.Id,
                a => new AccountDto { Id = a.Id, Code = a.Code, Name = a.Name, Level = a.Level, IsLeaf = a.IsLeaf, Type = a.Type });

            foreach (var account in accounts)
            {
                if (account.PearntAccountId is Guid parentId && map.TryGetValue(parentId, out var parent))
                {
                    parent.Children.Add(map[account.Id]);
                }
            }

            if (rootId is Guid rid && map.TryGetValue(rid, out var node))
            {
                return new List<AccountDto> { node };
            }

            return accounts
                .Where(a => a.PearntAccountId is null)
                .OrderBy(a => a.Code)
                .Select(a => map[a.Id])
                .ToList();
        }

        public async Task RenameAccountAsync(Guid accountId, string newName, CancellationToken cancellationToken)
        {
            var account = await _unitOfWork.Repository<Account>().Query(a => a.Id == accountId).FirstOrDefaultAsync(cancellationToken);
            if (account is null)
            {
                throw new Exception($"Account {accountId} not found.");
            }

            account.Name = newName;
            _unitOfWork.Repository<Account>().Update(account);
        }
    }
}
