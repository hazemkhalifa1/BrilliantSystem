using BrilliantSystem.Application.Features.Common.Dtos;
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

        public async Task<Guid> CreateAccountAsync(int parentCode, string accountName, int level, bool isLeaf, AccountType type, CancellationToken cancellationToken, Guid? parentId = null)
        {
            var parent = parentId is Guid pid
                ? await _unitOfWork.Repository<Account>().Query(a => a.Id == pid).FirstOrDefaultAsync(cancellationToken)
                : await _unitOfWork.Repository<Account>().Query(a => a.Code == parentCode).FirstOrDefaultAsync(cancellationToken);

            if (parent is null)
            {
                _logger.LogError("Parent branch is not found");
                throw new Exception("Parent branch is not found");
            }

            var leafSeq = await _unitOfWork.Repository<Account>().Query(a => a.ParentAccountId == parent.Id).OrderByDescending(x => x.Code).Select(x => x.Code).FirstOrDefaultAsync(cancellationToken);

            var id = Guid.NewGuid();

            if (parent.IsLeaf)
            {
                parent.IsLeaf = false;
                leafSeq = parent.Code;
            }

            if (level <= 0)
            {
                level = parent.Level + 1;
            }

            var newAcc = new Account
            {
                Id = id,
                Name = accountName,
                Level = level,
                IsLeaf = isLeaf,
                Code = leafSeq + (int)(Math.Pow(10, (level - 1))),
                ParentAccountId = parent.Id,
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

        public void GetAccountBranch(Guid LeafId, out string PartialAccountName, out string SubAccountName, out string MainAccountName, CancellationToken cancellationToken)
        {
            PartialAccountName = string.Empty;
            SubAccountName = string.Empty;
            MainAccountName = string.Empty;
            var accounts = new List<AccountDto>();
            var account = _unitOfWork.Repository<Account>().Query(a => a.Id == LeafId).FirstOrDefault();
            if (account is null)
            {
                _logger.LogError("Leaf with id {LeafId} is not found", LeafId);
                throw new Exception($"Leaf with id {LeafId} is not found");
            }

            while (account is not null)
            {
                switch (account.Level)
                {
                    case 1:
                        MainAccountName = account.Name;
                        break;
                    case 2:
                        SubAccountName = account.Name;
                        break;
                    case 3:
                        PartialAccountName = account.Name;
                        break;
                    default:
                        break;
                }
                if (account.ParentAccountId is null)
                    break;
                account = _unitOfWork.Repository<Account>().GetByIdAsync(account.ParentAccountId.Value).Result;
            }
        }

        public async Task<List<AccountDto>> GetChartAsync(Guid? rootId, CancellationToken cancellationToken)
        {
            var accounts = (await _unitOfWork.Repository<Account>().GetAllAsync(cancellationToken))
                .OrderByDescending(a => a.Level)
                .ThenBy(a => a.Code)
                .ToList();

            var map = accounts.ToDictionary(
                a => a.Id,
                a => new AccountDto { Id = a.Id, Code = a.Code, TotalCr = a.TotalCr, TotalDr = a.TotalDr, Name = a.Name, Level = a.Level, IsLeaf = a.IsLeaf, Type = a.Type });

            foreach (var account in accounts)
            {
                if (account.ParentAccountId is Guid parentId && map.TryGetValue(parentId, out var parent))
                {
                    parent.Children.Add(map[account.Id]);
                    parent.TotalDr += map[account.Id].TotalDr;
                    parent.TotalCr += map[account.Id].TotalCr;
                }
            }

            if (rootId is Guid rid && map.TryGetValue(rid, out var node))
            {
                return new List<AccountDto> { node };
            }

            return accounts
                .Where(a => a.ParentAccountId is null)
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
