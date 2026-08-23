using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Dtos;
using BrilliantSystem.Application.Interfaces.Accounts;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Accounts.Commands.CreateAccountCommand
{
    public class CreateAccountCommandHandler : IQueryHandler<CreateAccountCommand, AccountDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateAccountCommandHandler> _logger;
        private readonly IAccountService _accountService;

        public CreateAccountCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateAccountCommandHandler> logger, IAccountService accountService)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _accountService = accountService;
        }

        public async Task<AccountDto> Handle(CreateAccountCommand request, CancellationToken cancellationToken)
        {

            var AccId = await _accountService.CreateAccountAsync(request.PearntCode, request.Name, request.Leval, request.IsLeaf, request.AccountType, cancellationToken);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to create Account.");
                throw new Exception("Failed to create Account.");
            }

            var accountDto = await _unitOfWork.Repository<Account>().Query(a => a.Id == AccId).Select(a => new AccountDto
            {
                Id = a.Id,
                Code = a.Code,
                Name = a.Name,
            }).FirstOrDefaultAsync(cancellationToken);

            if (accountDto is null)
            {
                _logger.LogError("Failed to create Account.");
                throw new Exception("Failed to create Account.");
            }

            return accountDto;
        }
    }
}
