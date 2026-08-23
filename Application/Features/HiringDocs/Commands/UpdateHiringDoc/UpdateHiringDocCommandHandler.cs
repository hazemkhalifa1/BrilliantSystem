using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.HiringDocs.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.HiringDocs.Commands.UpdateHiringDoc
{
    public class UpdateHiringDocCommandHandler : IQueryHandler<UpdateHiringDocCommand, HiringDocDto>
    {
        private readonly ILogger<UpdateHiringDocCommandHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateHiringDocCommandHandler(ILogger<UpdateHiringDocCommandHandler> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<HiringDocDto> Handle(UpdateHiringDocCommand request, CancellationToken cancellationToken)
        {
            var oldEntity = await _unitOfWork.Repository<HiringDoc>()
                .Query(h => h.Id == request.Id)
                .FirstOrDefaultAsync();

            if (oldEntity is null)
            {
                _logger.LogError("HiringDoc With Id {Id} Not Found", request.Id);
                throw new NotFoundException("HiringDoc is not found");
            }

            UpdateHiringDocCommand.ToEntity(request, ref oldEntity);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to Update HiringDoc");
                throw new Exception("Failed to Update HiringDoc");
            }

            return HiringDocDto.ToDto.Compile()(oldEntity);
        }
    }
}
