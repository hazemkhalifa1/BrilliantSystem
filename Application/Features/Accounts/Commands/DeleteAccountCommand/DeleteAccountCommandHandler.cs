using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Accounts.Commands.DeleteAccountCommand
{
    public class DeleteAccountCommandHandler : IQueryHandler<DeleteAccountCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteAccountCommandHandler> _logger;

        public DeleteAccountCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteAccountCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteAccountCommand request, CancellationToken cancellationToken)
        {
            var account = await _unitOfWork.Repository<Account>().Query(a => a.Id == request.Id).Include(x => x.SubAccounts).FirstOrDefaultAsync(cancellationToken);

            if (account == null)
            {
                _logger.LogError("Account With Id : {id} is not found", request.Id);
                throw new Exception($"Account With Id : {request.Id} is not found");
            }

            _unitOfWork.Repository<Account>().Delete(account);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {

                _logger.LogError("Delete Account {Name} Filed", account.Name);
                throw new Exception($"Delete Account {account.Name} Filed");

            }
            return result > 0;
        }
    }
}
