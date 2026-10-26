using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.SheetOffers;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.SheetOffers.Commands.CreateSheetOffer
{
    public class CreateSheetOfferCommandHandler : IQueryHandler<CreateSheetOfferCommand, string>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateSheetOfferCommandHandler> _logger;

        public CreateSheetOfferCommandHandler(IUnitOfWork unitOfWork, ILogger<CreateSheetOfferCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<string> Handle(CreateSheetOfferCommand request, CancellationToken cancellationToken)
        {
            var entity = CreateSheetOfferCommand.ToEntity(request);

            // The code is generated, never typed: BE-QI-YY-ProjectNum-Rev00
            var projectNum = await _unitOfWork.Repository<Project>()
                .Query(p => p.Id == request.ProjectId)
                .Select(p => p.ProjectNum)
                .FirstOrDefaultAsync(cancellationToken);

            entity.Code = SheetOfferCode.First(request.Date.Year, projectNum);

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
