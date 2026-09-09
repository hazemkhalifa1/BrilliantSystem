using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Accounts.Commands.CreateAccount
{
    public class CreateAccountCommandHandler : ICommandHandler<CreateAccountCommand, Guid>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateAccountCommandHandler> _logger;

        public CreateAccountCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateAccountCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Guid> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {
            var parent = await _unitOfWork.Repository<Account>()
                .Query(a => a.Code == request.ParentCode)
                .FirstOrDefaultAsync(cancellationToken);

            if (parent is null)
            {
                _logger.LogError("Parent branch is not found for code {ParentCode}", request.ParentCode);
                throw new Exception("Parent branch is not found");
            }

            var leafSeq = await _unitOfWork.Repository<Account>()
                .Query(a => a.ParentAccountId == parent.Id)
                .OrderByDescending(x => x.Code)
                .Select(x => x.Code)
                .FirstOrDefaultAsync(cancellationToken);

            var id = Guid.NewGuid();
            var level = request.Level;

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
                Name = request.Name,
                Level = level,
                IsLeaf = true,
                Code = leafSeq + (int)(Math.Pow(10, level - 1)),
                ParentAccountId = parent.Id,
                Type = request.Type
            };

            await _unitOfWork.Repository<Account>().AddAsync(newAcc, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to create {AccountName} account", request.Name);
                throw new Exception($"Failed to create {request.Name} account");
            }

            return id;
        }
    }
}