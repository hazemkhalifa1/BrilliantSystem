using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Brands.DTOs;

namespace BrilliantSystem.Application.Features.Brands.Commands.CreateBrand
{
    public record CreateBrandCommand : ICommand<bool>
    {
        public string Name { get; set; } = string.Empty;
    }
}
