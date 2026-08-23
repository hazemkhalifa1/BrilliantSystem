using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.BOMLists.Commands.DeleteBOMList
{
    public class DeleteBOMListCommandHandler : IQueryHandler<DeleteBOMListCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteBOMListCommandHandler> _logger;

        public DeleteBOMListCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteBOMListCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteBOMListCommand request, CancellationToken cancellationToken)
        {
            var bomList = await _unitOfWork.Repository<BOMList>().Query(b => b.Id == request.Id).Include(b => b.BOMListItems).FirstAsync(cancellationToken);

            if (bomList is null)
            {
                _logger.LogError("LeaveRecord With Id {Id} Not Found", request.Id);
                throw new NotFoundException("LeaveRecord is not found");
            }

            _unitOfWork.Repository<BOMList>().Delete(bomList);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Filed to delete BOMList");
                throw new Exception("Filed to delete BOMList");
            }

            return true;
        }
    }
}
