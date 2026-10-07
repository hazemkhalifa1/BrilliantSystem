using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Products.Queries.GetProductNames
{
    public class GetProductNamesQueryHandler : IQueryHandler<GetProductNamesQuery, List<ItemNameDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetProductNamesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ItemNameDto>> Handle(GetProductNamesQuery request, CancellationToken cancellationToken)
        {
            var ListProductNames = await _unitOfWork.Repository<Product>().Query().Select(p => new ItemNameDto
            {
                Id = p.Id,
                Name = p.Name
            }).ToListAsync(cancellationToken);
            return ListProductNames;
        }
    }
}
