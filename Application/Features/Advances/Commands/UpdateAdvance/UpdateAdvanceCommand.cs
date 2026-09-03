using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Advances.Dtos;

namespace BrilliantSystem.Application.Features.Advances.Commands.UpdateAdvance
{
    public record UpdateAdvanceCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public decimal Amount { get; set; }
        public string EmployeeName { get; set; } = null!;
        public string DocNum { get; set; } = null!;
        public string Description { get; set; } = null!;
        public DateOnly Date { get; set; }
        public List<AdvanceMonetaryCategoryDto> AdvanceMonetaryCategoryDtos { get; set; } = new List<AdvanceMonetaryCategoryDto>();
        public Guid CashId { get; set; }
    }
}
