using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BOMLists.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.BOMLists.Commands.CreateBOMList
{
    public class CreateBOMListCommandHandler : IQueryHandler<CreateBOMListCommand, BOMListDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateBOMListCommandHandler> _logger;

        public CreateBOMListCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateBOMListCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<BOMListDto> Handle(CreateBOMListCommand request, CancellationToken cancellationToken)
        {
            var entity = CreateBOMListCommand.ToEntity(request);

            await _unitOfWork.Repository<BOMList>().AddAsync(entity, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating BOMList Filed");
                throw new Exception("Filed to create BOMList");
            }

            return BOMListDto.ToDto.Compile()(entity);
        }
    }
}
