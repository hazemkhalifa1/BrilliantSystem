using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BOMLists.Dtos;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.BOMLists.Commands.CreateBOMList
{
    public record CreateBOMListCommand : IQuery<BOMListDto>
    {
        public string Name { get; set; } = string.Empty;
        public Guid FinalProductId { get; set; }
        public List<CommandBOMListItems> BOMListItems { get; set; } = new List<CommandBOMListItems>();

        public static BOMList ToEntity(CreateBOMListCommand command)
        {
            return new BOMList
            {
                Name = command.Name,
                FinalProductId = command.FinalProductId,
                BOMListItems = command.BOMListItems.Select(b => new BOMListItem { ComponentProductId = b.ComponentProductId, Quantity = b.Quantity }).ToList()
            };
        }
    }

}
