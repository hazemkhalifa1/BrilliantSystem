using BrilliantSystem.Domain.Entities;
using System.Linq.Expressions;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Dtos
{
    public class HiringDocDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public static Expression<Func<HiringDoc, HiringDocDto>> ToDto =>
            h => new HiringDocDto
            {
                Name = h.Name
            };
    }
}