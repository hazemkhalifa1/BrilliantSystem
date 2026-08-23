using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.HiringDocs.Dtos;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.HiringDocs.Commands.UpdateHiringDoc
{
    public record UpdateHiringDocCommand : IQuery<HiringDocDto>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public Guid HiringDocTypeId { get; set; }

        public static HiringDoc ToEntity(UpdateHiringDocCommand command, ref HiringDoc entity)
        {
            entity.Name = command.Name;
            entity.HiringDocTypeId = command.HiringDocTypeId;
            return entity;
        }
    }
}
