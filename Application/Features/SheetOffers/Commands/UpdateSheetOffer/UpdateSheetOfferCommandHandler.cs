using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.SheetOffers.Commands.UpdateSheetOffer
{
    public class UpdateSheetOfferCommandHandler : IQueryHandler<UpdateSheetOfferCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateSheetOfferCommandHandler> _logger;

        public UpdateSheetOfferCommandHandler(ILogger<UpdateSheetOfferCommandHandler> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(UpdateSheetOfferCommand request, CancellationToken cancellationToken)
        {
            var existing = await _unitOfWork.Repository<SheetOffer>()
                .Query(s => s.Id == request.Id)
                .Include(s => s.SheetOfferAreas)
                    .ThenInclude(a => a.SheetOfferAreaItems)
                .FirstOrDefaultAsync(cancellationToken);

            if (existing is null)
            {
                _logger.LogError("SheetOffer With Id {Id} Not Found", request.Id);
                throw new NotFoundException("SheetOffer is not found");
            }

            if (request.IsNewRev)
            {
                var previousCode = existing.Code;

                var projectNum = await _unitOfWork.Repository<Project>()
                    .Query(p => p.Id == request.ProjectId)
                    .Select(p => p.ProjectNum)
                    .FirstOrDefaultAsync(cancellationToken);

                var newRev = new SheetOffer();           // Id هيتولد جديد
                UpdateSheetOfferCommand.ToEntity(request, ref newRev);
                newRev.Code = SheetOfferCode.Next(previousCode, request.Date.Year, projectNum);

                await _unitOfWork.Repository<SheetOffer>().AddAsync(newRev);
            }
            else
            {
                // ToEntity بتعمل Clear() جوّاها، فمش محتاج تعملها هنا
                UpdateSheetOfferCommand.ToEntity(request, ref existing);
            }

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to Update SheetOffer");
                throw new Exception("Failed to Update SheetOffer");
            }

            return true;
        }
    }
}
