using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.BOMLists.Dtos;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.BOMLists.Commands.UpdateBOMList
{
    public record UpdateBOMListCommand : IQuery<BOMListDto>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid FinalProductId { get; set; }
        public List<CommandBOMListItems> BOMListItems { get; set; } = new List<CommandBOMListItems>();

        public static BOMList ToEntity(UpdateBOMListCommand command, ref BOMList entity)
        {
            entity.Name = command.Name;
            entity.FinalProductId = command.FinalProductId;
            entity.BOMListItems.Clear();
            foreach (var item in command.BOMListItems)
            {
                entity.BOMListItems.Add(new BOMListItem
                {
                    ComponentProductId = item.ComponentProductId,
                    Quantity = item.Quantity
                });
            }
            return entity;
        }
    }
}
