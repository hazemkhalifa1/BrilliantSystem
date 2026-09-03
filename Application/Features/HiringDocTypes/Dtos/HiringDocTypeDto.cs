using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Dtos
{
    public class HiringDocTypeDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<HiringDocDto> HiringDocDtos { get; set; } = new List<HiringDocDto>();

        public static Expression<Func<HiringDocType, HiringDocTypeDto>> ToDto =>
            hdt => new HiringDocTypeDto
            {
                Id = hdt.Id,
                Name = hdt.Name,
                HiringDocDtos = hdt.HiringDocs.Select(h => new HiringDocDto
                {
                    Id = h.Id,
                    Name = h.Name
                }).ToList()
            };
    }
}
