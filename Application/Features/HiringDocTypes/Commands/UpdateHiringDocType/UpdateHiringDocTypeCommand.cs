using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.HiringDocTypes.Dtos;
using BrilliantSystem.Domain.Entities;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Commands.UpdateHiringDocType
{
    public record UpdateHiringDocTypeCommand : IQuery<HiringDocTypeDto>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<HiringDocDto> HiringDocDtos { get; set; } = new List<HiringDocDto>();

        public static HiringDocType ToEntity(UpdateHiringDocTypeCommand command, ref HiringDocType entity)
        {
            entity.Name = command.Name;

            // الـ IDs اللي جايين من الـ request
            var incomingIds = command.HiringDocDtos.Select(d => d.Id).ToList();

            // امسح اللي مش موجود في الـ request
            var toRemove = entity.HiringDocs
                .Where(d => !incomingIds.Contains(d.Id))
                .ToList();

            foreach (var doc in toRemove)
                entity.HiringDocs.Remove(doc);

            // Update الموجودين أو Add الجدد
            foreach (var doc in command.HiringDocDtos)
            {
                var existing = entity.HiringDocs.FirstOrDefault(d => d.Id == doc.Id);
                if (existing is not null)
                {
                    // Update
                    existing.Name = doc.Name;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    // Add جديد
                    entity.HiringDocs.Add(new HiringDoc
                    {
                        Id = doc.Id,
                        Name = doc.Name,
                        UpdatedAt = DateTime.UtcNow,
                    });
                }
            }

            return entity;
        }
    }
}
