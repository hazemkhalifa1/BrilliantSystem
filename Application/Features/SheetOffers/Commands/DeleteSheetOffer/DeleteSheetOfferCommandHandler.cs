using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.SheetOffers.Commands.DeleteSheetOffer
{
    public class DeleteSheetOfferCommandHandler : IQueryHandler<DeleteSheetOfferCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteSheetOfferCommandHandler> _logger;

        public DeleteSheetOfferCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteSheetOfferCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteSheetOfferCommand request, CancellationToken cancellationToken)
        {
            var sheetOffer = await _unitOfWork.Repository<SheetOffer>()
                .Query(s => s.Id == request.Id)
                .Include(s => s.SheetOfferAreas)
                    .ThenInclude(a => a.SheetOfferAreaItems)
                .FirstAsync(cancellationToken);

            _unitOfWork.Repository<SheetOffer>().Delete(sheetOffer);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to delete SheetOffer");
                throw new Exception("Failed to delete SheetOffer");
            }

            return true;
        }
    }
}
