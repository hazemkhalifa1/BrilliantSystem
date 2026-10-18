using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.SheetOffers.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.SheetOffers.Commands.CreateSheetOffer
{
    public class CreateSheetOfferCommandHandler : IQueryHandler<CreateSheetOfferCommand, SheetOfferDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateSheetOfferCommandHandler> _logger;

        public CreateSheetOfferCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateSheetOfferCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<SheetOfferDto> Handle(CreateSheetOfferCommand request, CancellationToken cancellationToken)
        {
            var entity = CreateSheetOfferCommand.ToEntity(request);

            await _unitOfWork.Repository<SheetOffer>().AddAsync(entity, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating SheetOffer Failed");
                throw new Exception("Failed to create SheetOffer");
            }

            return await _unitOfWork.Repository<SheetOffer>()
                .Query(s => s.Id == entity.Id)
                .Select(SheetOfferDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken)
                ?? throw new Exception("Failed to load created SheetOffer");
        }
    }
}
