using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Banks.Commands.DeleteBank
{
    public record DeleteBankCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
    }
}