using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Accounts.Commands.RenameAccount
{
    public class RenameAccountCommandHandler : ICommandHandler<RenameAccountCommand, Unit>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<RenameAccountCommandHandler> _logger;

        public RenameAccountCommandHandler(IUnitOfWork unitOfWork, ILogger<RenameAccountCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<Unit> Handle(RenameAccountCommand request, CancellationToken cancellationToken)
        {
            var account = await _unitOfWork.Repository<Account>()
                .Query(a => a.Id == request.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (account is null)
            {
                _logger.LogError("Account {AccountId} not found.", request.Id);
                throw new Exception($"Account {request.Id} not found.");
            }

            account.Name = request.Name;
            _unitOfWork.Repository<Account>().Update(account);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to rename account {AccountId}.", request.Id);
                throw new Exception($"Failed to rename account {request.Id}.");
            }

            return Unit.Value;
        }
    }
}