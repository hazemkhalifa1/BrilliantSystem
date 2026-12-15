using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Sectors.Queries.GetSectorsNames
{
    public class GetSectorsNamesQueryHandler : IQueryHandler<GetSectorsNamesQuery, List<ItemNameDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetSectorsNamesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<ItemNameDto>> Handle(GetSectorsNamesQuery request, CancellationToken cancellationToken)
        {
            var query = _unitOfWork.Repository<Sector>().Query();

            query = request.search switch
            {
                "c" =>
                    query.Where(s => s.ParentSectorId != null),

                "p" =>
                    query.Where(s => s.ParentSectorId == null),

                _ =>
                    query
            };

            var sectorNames = await query
                .Select(c => new ItemNameDto
                {
                    Id = c.Id,
                    Name = c.Name,
                    ParentCategoryId = c.ParentSectorId
                })
                .ToListAsync(cancellationToken);

            // hierarchical order: DFS from the roots so clients can render the
            // tree (with indentation) straight away.
            var ordered = OrderHierarchically(sectorNames);
            return ordered;
        }

        /// <summary>Orders a flat sector list depth-first from its roots.</summary>
        public static List<ItemNameDto> OrderHierarchically(List<ItemNameDto> flat)
        {
            var byParent = flat.GroupBy(c => c.ParentCategoryId ?? Guid.Empty)
                .ToDictionary(g => g.Key, g => g.OrderBy(c => c.Name).ToList());
            var result = new List<ItemNameDto>(flat.Count);
            void Dfs(Guid? parent)
            {
                if (!byParent.TryGetValue(parent ?? Guid.Empty, out var children)) return;
                foreach (var c in children)
                {
                    result.Add(c);
                    Dfs(c.Id);
                }
            }
            Dfs(null);
            // safety net: orphans (broken parent chain) still appear
            if (result.Count < flat.Count)
            {
                var seen = result.Select(c => c.Id).ToHashSet();
                result.AddRange(flat.Where(c => !seen.Contains(c.Id)).OrderBy(c => c.Name));
            }
            return result;
        }
    }
}
