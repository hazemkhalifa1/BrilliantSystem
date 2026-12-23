using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;

namespace BrilliantSystem.Application.Features.SalesDatas.Commands.UpdateSalesData
{
    public class UpdateSalesDataCommandHandler : ICommandHandler<UpdateSalesDataCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateSalesDataCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(UpdateSalesDataCommand request, CancellationToken cancellationToken)
        {
            var oldEntity = await _unitOfWork.Repository<SalesData>().GetByIdAsync(request.Id, cancellationToken);

            if (oldEntity is null)
                throw new NotFoundException("SalesData", request.Id);
            var requestEmails = request.ContactPeople.Select(r => r.Email).ToList();

            if (await _unitOfWork.Repository<Customer>().ExistsAsync(
                    c => c.ContactPeople.Any(cp => requestEmails.Contains(cp.Email) && c.Id != request.Id), cancellationToken))
                throw new ConflictException("Attempted to create a customer with a duplicate email.");

            UpdateSalesDataCommand.ToEntity(request, ref oldEntity);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
                throw new Exception("Failed to update SalesData.");

            return true;
        }
    }
}
