using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.HiringDocTypes.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Commands.UpdateHiringDocType
{
    public class UpdateHiringDocTypeCommandHandler : IQueryHandler<UpdateHiringDocTypeCommand, HiringDocTypeDto>
    {
        private readonly ILogger<UpdateHiringDocTypeCommandHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateHiringDocTypeCommandHandler(ILogger<UpdateHiringDocTypeCommandHandler> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<HiringDocTypeDto> Handle(UpdateHiringDocTypeCommand request, CancellationToken cancellationToken)
        {
            var oldEntity = await _unitOfWork.Repository<HiringDocType>()
                .Query(h => h.Id == request.Id)
                .FirstOrDefaultAsync();

            if (oldEntity is null)
            {
                _logger.LogError("HiringDocType With Id {Id} Not Found", request.Id);
                throw new NotFoundException("HiringDocType is not found");
            }

            UpdateHiringDocTypeCommand.ToEntity(request, ref oldEntity);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to Update HiringDocType");
                throw new Exception("Failed to Update HiringDocType");
            }

            return HiringDocTypeDto.ToDto.Compile()(oldEntity);
        }
    }
}
