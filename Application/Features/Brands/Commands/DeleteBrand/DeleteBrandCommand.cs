using BrilliantSystem.Application.Common;

namespace BrilliantSystem.Application.Features.Brands.Commands.DeleteBrand
{
    public record DeleteBrandCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
    }
}
