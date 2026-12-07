using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.Sectors.DTOs
{
    public class SectorDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid? ParentSectorId { get; set; }

        public static Expression<Func<Sector, SectorDto>> FromEntity =>
            c => new SectorDto
            {
                Id = c.Id,
                Name = c.Name,
                ParentSectorId = c.ParentSectorId
            };
    }
}
