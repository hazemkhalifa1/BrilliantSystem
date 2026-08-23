using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.BOMLists.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.BOMLists.Commands.UpdateBOMList
{
    public class UpdateBOMListCommandHandler : IQueryHandler<UpdateBOMListCommand, BOMListDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateBOMListCommandHandler> _logger;

        public UpdateBOMListCommandHandler(ILogger<UpdateBOMListCommandHandler> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<BOMListDto> Handle(UpdateBOMListCommand request, CancellationToken cancellationToken)
        {
            var oldEntity = await _unitOfWork.Repository<BOMList>()
                .Query(b => b.Id == request.Id)
                .Include(b => b.BOMListItems)
                .FirstOrDefaultAsync();

            if (oldEntity is null)
            {
                _logger.LogError("BOMList With Id {Id} Not Found", request.Id);
                throw new NotFoundException("BOMList is not found");
            }

            UpdateBOMListCommand.ToEntity(request, ref oldEntity);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Filed to Update BOMList");
                throw new Exception("Filed to Update BOMList");
            }

            return BOMListDto.ToDto.Compile()(oldEntity);
        }
    }
}
