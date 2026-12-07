using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.SheetOffers.Commands.CreateSheetOffer
{
    public class CreateSheetOfferCommandHandler : IQueryHandler<CreateSheetOfferCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ISequenceService _sequenceService;
        private readonly ILogger<CreateSheetOfferCommandHandler> _logger;

        public CreateSheetOfferCommandHandler(IUnitOfWork unitOfWork, ISequenceService sequenceService, ILogger<CreateSheetOfferCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _sequenceService = sequenceService;
            _logger = logger;
        }

        public async Task<string> Handle(CreateSheetOfferCommand request, CancellationToken cancellationToken)
        {
            var entity = CreateSheetOfferCommand.ToEntity(request);
            entity.OfferNum = await _sequenceService.NextAsync(ISequenceService.Offer, cancellationToken);

            // The code is generated, never typed: BE-QI-YY-OfferNum-Rev00

            entity.Code = SheetOfferCode.First(request.Date.Year, entity.OfferNum);

            await _unitOfWork.Repository<SheetOffer>().AddAsync(entity, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating SheetOffer Failed");
                throw new Exception("Failed to create SheetOffer");
            }

            return entity.Code;
        }
    }
}
