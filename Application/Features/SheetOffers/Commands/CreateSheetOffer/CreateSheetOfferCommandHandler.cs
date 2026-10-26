using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.SheetOffers.Commands.CreateSheetOffer
{
    public class CreateSheetOfferCommandHandler : IQueryHandler<CreateSheetOfferCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateSheetOfferCommandHandler> _logger;

        public CreateSheetOfferCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateSheetOfferCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(CreateSheetOfferCommand request, CancellationToken cancellationToken)
        {
            var entity = CreateSheetOfferCommand.ToEntity(request);

            await _unitOfWork.Repository<SheetOffer>().AddAsync(entity, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating SheetOffer Failed");
                throw new Exception("Failed to create SheetOffer");
            }

            return true;
        }
    }
}
