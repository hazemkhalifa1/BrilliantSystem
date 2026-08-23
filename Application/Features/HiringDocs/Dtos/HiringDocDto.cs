using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.HiringDocs.Dtos
{
    public class HiringDocDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string HiringDocTypeName { get; set; } = string.Empty;

        public static Expression<Func<HiringDoc, HiringDocDto>> ToDto =>
            hd => new HiringDocDto
            {
                Id = hd.Id,
                Name = hd.Name,
                HiringDocTypeName = hd.HiringDocType.Name
            };
    }
}
