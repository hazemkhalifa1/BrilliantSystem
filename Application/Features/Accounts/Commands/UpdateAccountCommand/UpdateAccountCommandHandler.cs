using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Accounts.Commands.UpdateAccountCommand
{
    public class UpdateAccountCommandHandler : IQueryHandler<UpdateAccountCommand, AccountDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateAccountCommandHandler> _logger;

        public UpdateAccountCommandHandler(IUnitOfWork unitOfWork, ILogger<UpdateAccountCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<AccountDto> Handle(UpdateAccountCommand request, CancellationToken cancellationToken)
        {
            var Acc = await _unitOfWork.Repository<Account>().SingleOrDefaultAsync(a => a.Id == request.Id);
            if (Acc == null)
            {
                _logger.LogError("Account With Id : {id} is not found", request.Id);
                throw new Exception($"Account With Id : {request.Id} is not found");
            }
            if (Acc.Name != request.Name)
                Acc.Name = request.Name;
            if (Acc.PearntAccountId != request.ParentId)
            {
                if (await _unitOfWork.Repository<Account>().ExistsAsync(a => a.Id == request.ParentId, cancellationToken))
                    Acc.PearntAccountId = request.ParentId;
            }

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Update Account {Name} Filed", Acc.Name);
                throw new Exception($"Update Account {Acc.Name} Filed");
            }

            return new AccountDto
            {
                Id = Acc.Id,
                Name = Acc.Name,
                Code = Acc.Code,
            };
        }
    }
}
