using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;

namespace BrilliantSystem.Application.Features.SalesDatas.Commands.DeleteSalesData
{
    public record DeleteSalesDataCommand(Guid Id) : ICommand<bool>;
    public class DeleteSalesDataCommandHandler : ICommandHandler<DeleteSalesDataCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;

        public DeleteSalesDataCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(DeleteSalesDataCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<SalesData>().GetByIdAsync(request.Id, cancellationToken);

            if (entity is null)
                throw new NotFoundException("SalesData", request.Id);

            _unitOfWork.Repository<SalesData>().Delete(entity);

            await _unitOfWork.CompleteAsync(cancellationToken);

            return true;
        }
    }
}
