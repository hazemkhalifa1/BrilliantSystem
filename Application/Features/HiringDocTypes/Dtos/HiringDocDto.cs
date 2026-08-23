using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Dtos
{
    public class HiringDocDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public static Func<HiringDoc, HiringDocDto> ToDto =>
            h => new HiringDocDto
            {
                Name = h.Name
            };
    }
}