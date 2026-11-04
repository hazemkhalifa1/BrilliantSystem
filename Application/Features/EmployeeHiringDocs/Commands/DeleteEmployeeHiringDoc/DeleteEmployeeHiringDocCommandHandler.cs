using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.DeleteEmployeeHiringDoc
{
    public class DeleteEmployeeHiringDocCommandHandler : IQueryHandler<DeleteEmployeeHiringDocCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<DeleteEmployeeHiringDocCommandHandler> _logger;

        public DeleteEmployeeHiringDocCommandHandler(IUnitOfWork unitOfWork, ILogger<DeleteEmployeeHiringDocCommandHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(DeleteEmployeeHiringDocCommand request, CancellationToken cancellationToken)
        {
            var employeeHiringDoc = await _unitOfWork.Repository<EmployeeHiringDoc>()
                .Query(ehd => ehd.Id == request.Id)
                .FirstAsync(cancellationToken);

            if (employeeHiringDoc is null)
            {
                _logger.LogError("EmployeeHiringDoc With Id {Id} Not Found", request.Id);
                throw new NotFoundException("EmployeeHiringDoc is not found");
            }

            _unitOfWork.Repository<EmployeeHiringDoc>().Delete(employeeHiringDoc);
            var result = await _unitOfWork.CompleteAsync(cancellationToken);
            if (result <= 0)
            {
                _logger.LogError("Failed to delete EmployeeHiringDoc");
                throw new Exception("Failed to delete EmployeeHiringDoc");
            }

            // The database row is gone — remove the stored file too. Best effort:
            // a locked/unwritable file must not roll back or fail the operation.
            if (!string.IsNullOrWhiteSpace(employeeHiringDoc.FilePath))
            {
                try
                {
                    if (System.IO.File.Exists(employeeHiringDoc.FilePath))
                        System.IO.File.Delete(employeeHiringDoc.FilePath);
                }
                catch (IOException ex)
                {
                    _logger.LogWarning(ex,
                        "Deleted hiring doc {Id} but could not remove file '{FilePath}'.",
                        request.Id, employeeHiringDoc.FilePath);
                }
            }

            return true;
        }
    }
}
