using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;

namespace BrilliantSystem.Application.Features.Products.Queries.GetProductsCount
{
    public record GetProductsCountQuery : IQuery<int>;
    public class GetProductsCountQueryHandler : IQueryHandler<GetProductsCountQuery, int>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetProductsCountQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(GetProductsCountQuery request, CancellationToken cancellationToken)
        => await _unitOfWork.Repository<Product>().GetCountAsync(cancellationToken: cancellationToken);
    }
}
