using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.SalesDatas.Commands.CreateSalesData
{
    public class CreateSalesDataCommandHandler : ICommandHandler<CreateSalesDataCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateSalesDataCommandHandler> _logger;

        public CreateSalesDataCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateSalesDataCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(CreateSalesDataCommand request, CancellationToken cancellationToken)
        {
            var requestEmails = request.ContactPeople.Select(r => r.Email).ToList();

            if (await _unitOfWork.Repository<Customer>().ExistsAsync(
                    c => c.ContactPeople.Any(cp => requestEmails.Contains(cp.Email)), cancellationToken))
            {
                _logger.LogWarning("Attempted to create a customer with a duplicate email.");
                throw new ConflictException($"Attempted to create a customer with a duplicate email.");
            }

            var entity = CreateSalesDataCommand.ToEntity(request);
            await _unitOfWork.Repository<SalesData>().AddAsync(entity, cancellationToken);
            await _unitOfWork.CompleteAsync(cancellationToken);
            return true;
        }
    }
}
