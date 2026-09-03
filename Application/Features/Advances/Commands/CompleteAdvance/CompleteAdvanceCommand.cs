using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Advances.Dtos;

namespace BrilliantSystem.Application.Features.Advances.Commands.CompleteAdvance
{
    public record CompleteAdvanceCommand : ICommand<bool>
    {
        public Guid UserId { get; set; }
        public Guid Id { get; set; }
        public List<CompleteCashTransactionInputDto> CashTransactionDtos { get; set; } = new List<CompleteCashTransactionInputDto>();
        public List<AdvanceMonetaryCategoryDto> AdvanceMonetaryCategoryDtos { get; set; } = new List<AdvanceMonetaryCategoryDto>();

    }
}
