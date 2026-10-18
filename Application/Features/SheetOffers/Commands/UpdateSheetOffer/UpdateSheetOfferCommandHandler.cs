using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.SheetOffers.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.SheetOffers.Commands.UpdateSheetOffer
{
    public class UpdateSheetOfferCommandHandler : IQueryHandler<UpdateSheetOfferCommand, SheetOfferDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateSheetOfferCommandHandler> _logger;

        public UpdateSheetOfferCommandHandler(ILogger<UpdateSheetOfferCommandHandler> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<SheetOfferDto> Handle(UpdateSheetOfferCommand request, CancellationToken cancellationToken)
        {
            var oldEntity = await _unitOfWork.Repository<SheetOffer>()
                .Query(s => s.Id == request.Id)
                .Include(s => s.SheetOfferAreas)
                    .ThenInclude(a => a.SheetOfferAreaItems)
                .FirstOrDefaultAsync();

            if (oldEntity is null)
            {
                _logger.LogError("SheetOffer With Id {Id} Not Found", request.Id);
                throw new NotFoundException("SheetOffer is not found");
            }
            oldEntity.SheetOfferAreas.Clear();
            UpdateSheetOfferCommand.ToEntity(request, ref oldEntity);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to Update SheetOffer");
                throw new Exception("Failed to Update SheetOffer");
            }

            return await _unitOfWork.Repository<SheetOffer>()
                .Query(s => s.Id == oldEntity.Id)
                .Select(SheetOfferDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new Exception("Failed to load updated SheetOffer");
        }
    }
}
