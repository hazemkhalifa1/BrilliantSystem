using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.HiringDocTypes.Dtos;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Commands.CreateHiringDocType
{
    public record CreateHiringDocTypeCommand : IQuery<HiringDocTypeDto>
    {
        public string Name { get; set; } = string.Empty;
        public List<HiringDocDto> HiringDocDtos { get; set; } = new List<HiringDocDto>();

        public static HiringDocType ToEntity(CreateHiringDocTypeCommand command)
        {
            return new HiringDocType
            {
                Name = command.Name,
                HiringDocs = command.HiringDocDtos.Select(h => new HiringDoc
                {
                    Name = h.Name
                }).ToList(),
            };
        }
    }
}
