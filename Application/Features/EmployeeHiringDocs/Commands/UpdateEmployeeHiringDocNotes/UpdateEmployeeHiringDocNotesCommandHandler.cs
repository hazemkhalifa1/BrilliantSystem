using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.UpdateEmployeeHiringDocNotes
{
    /// <summary>
    /// Updates only the notes of an existing doc record (an uploaded file or a
    /// "no need" placeholder) without touching its stored file.
    /// </summary>
    public class UpdateEmployeeHiringDocNotesCommandHandler : IQueryHandler<UpdateEmployeeHiringDocNotesCommand, EmployeeHiringDocDto>
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateEmployeeHiringDocNotesCommandHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<EmployeeHiringDocDto> Handle(UpdateEmployeeHiringDocNotesCommand request, CancellationToken cancellationToken)
        {
            var doc = await _unitOfWork.Repository<EmployeeHiringDoc>()
                .Query(ehd => ehd.Id == request.Id)
                .FirstOrDefaultAsync(cancellationToken);

            if (doc is null)
                throw new NotFoundException("EmployeeHiringDoc is not found");

            doc.Notes = request.Notes ?? string.Empty;

            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
                throw new Exception("Failed to update EmployeeHiringDoc notes");

            return EmployeeHiringDocDto.FromEntity(doc);
        }
    }
}
