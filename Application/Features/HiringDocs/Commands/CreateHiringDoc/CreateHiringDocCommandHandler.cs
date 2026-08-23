using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.HiringDocs.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.HiringDocs.Commands.CreateHiringDoc
{
    public class CreateHiringDocCommandHandler : IQueryHandler<CreateHiringDocCommand, HiringDocDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateHiringDocCommandHandler> _logger;

        public CreateHiringDocCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateHiringDocCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<HiringDocDto> Handle(CreateHiringDocCommand request, CancellationToken cancellationToken)
        {
            var entity = CreateHiringDocCommand.ToEntity(request);

            await _unitOfWork.Repository<HiringDoc>().AddAsync(entity, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating HiringDoc Failed");
                throw new Exception("Failed to create HiringDoc");
            }

            return HiringDocDto.ToDto.Compile()(entity);
        }
    }
}
