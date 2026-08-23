using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.HiringDocTypes.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Commands.CreateHiringDocType
{
    public class CreateHiringDocTypeCommandHandler : IQueryHandler<CreateHiringDocTypeCommand, HiringDocTypeDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateHiringDocTypeCommandHandler> _logger;

        public CreateHiringDocTypeCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateHiringDocTypeCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<HiringDocTypeDto> Handle(CreateHiringDocTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = CreateHiringDocTypeCommand.ToEntity(request);

            await _unitOfWork.Repository<HiringDocType>().AddAsync(entity, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating HiringDocType Failed");
                throw new Exception("Failed to create HiringDocType");
            }

            return HiringDocTypeDto.ToDto.Compile()(entity);
        }
    }
}
