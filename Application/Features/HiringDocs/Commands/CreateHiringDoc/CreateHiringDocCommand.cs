using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.HiringDocs.Dtos;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.HiringDocs.Commands.CreateHiringDoc
{
    public record CreateHiringDocCommand : IQuery<HiringDocDto>
    {
        public string Name { get; set; } = string.Empty;
        public Guid HiringDocTypeId { get; set; }

        public static HiringDoc ToEntity(CreateHiringDocCommand command)
        {
            return new HiringDoc
            {
                Name = command.Name,
                HiringDocTypeId = command.HiringDocTypeId
            };
        }
    }
}
