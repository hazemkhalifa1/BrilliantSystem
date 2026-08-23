using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.BOMLists.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.BOMLists.Queries.GetBOMListById
{
    public class GetBOMListByIdQueryHandler : IQueryHandler<GetBOMListByIdQuery, BOMListDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetBOMListByIdQueryHandler> _logger;

        public GetBOMListByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetBOMListByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<BOMListDto> Handle(GetBOMListByIdQuery request, CancellationToken cancellationToken)
        {
            var bomList = _unitOfWork.Repository<BOMList>()
                .Query(b => b.Id == request.Id)
                .AsNoTracking()
                .Include(b => b.FinalProduct)
                .Include(b => b.BOMListItems)
                .Select(BOMListDto.ToDto)
                .FirstOrDefault();

            if (bomList == null)
            {
                _logger.LogWarning("BOMList with Id : {Id} NotFound", request.Id);
                throw new NotFoundException("BOMList Not Found");
            }

            return bomList;
        }
    }
}
