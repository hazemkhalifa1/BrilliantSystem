using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.HiringDocTypes.Dtos;
using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Commands.UpdateHiringDocType
{
    public class UpdateHiringDocTypeCommandHandler : IQueryHandler<UpdateHiringDocTypeCommand, HiringDocTypeDto>
    {
        private readonly ILogger<UpdateHiringDocTypeCommandHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateHiringDocTypeCommandHandler(ILogger<UpdateHiringDocTypeCommandHandler> logger, IUnitOfWork unitOfWork)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        public async Task<HiringDocTypeDto> Handle(UpdateHiringDocTypeCommand request, CancellationToken cancellationToken)
        {
            var oldEntity = await _unitOfWork.Repository<HiringDocType>()
                .Query(h => h.Id == request.Id)
                .Include(h => h.HiringDocs)
                .FirstOrDefaultAsync();

            if (oldEntity is null)
            {
                _logger.LogError("HiringDocType With Id {Id} Not Found", request.Id);
                throw new NotFoundException("HiringDocType is not found");
            }

            if (oldEntity.Name != request.Name)
                oldEntity.Name = request.Name;

            var incomingIds = request.HiringDocDtos.Select(r => r.Id);

            var toRemove = oldEntity.HiringDocs
                .Where(d => !incomingIds.Contains(d.Id))
                .ToList();
            var PathsToRemove = new List<string>();
            foreach (var doc in toRemove)
            {
                var path = await _unitOfWork.Repository<EmployeeHiringDoc>().Query(eh => eh.HiringDocId == doc.Id).Select(eh => eh.FilePath).FirstOrDefaultAsync(cancellationToken);
                oldEntity.HiringDocs.Remove(doc);
                PathsToRemove.Add(path);
            }

            foreach (var doc in request.HiringDocDtos)
            {
                var existing = oldEntity.HiringDocs.FirstOrDefault(d => d.Id == doc.Id);
                if (existing is not null)
                {
                    // Update
                    existing.Name = doc.Name;
                    existing.UpdatedAt = DateTime.UtcNow;
                }
                else
                {
                    // Add جديد
                    oldEntity.HiringDocs.Add(new HiringDoc
                    {
                        Id = doc.Id,
                        Name = doc.Name,
                        UpdatedAt = DateTime.UtcNow,
                    });
                }
            }

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to Update HiringDocType");
                throw new Exception("Failed to Update HiringDocType");
            }



            foreach (var path in PathsToRemove)
                DocumentSetting.DeleteFile(path);

            return HiringDocTypeDto.ToDto.Compile()(oldEntity);
        }
    }
}
