using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Common.Dtos;

namespace BrilliantSystem.Application.Features.Cashs.Commands.UpdateCash
{
    public record UpdateCashCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = null!;
        public decimal Balance { get; set; }
        public List<MonetaryCategoryDto> MonetaryCategories { get; set; } = new List<MonetaryCategoryDto>();
    }
}
