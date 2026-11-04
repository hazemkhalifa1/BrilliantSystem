using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos;
using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.UpdateEmployeeHiringDoc
{
    public class UpdateEmployeeHiringDocCommandHandler : IQueryHandler<UpdateEmployeeHiringDocCommand, EmployeeHiringDocDto>
    {
        private readonly ILogger<UpdateEmployeeHiringDocCommandHandler> _logger;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _env;

        public UpdateEmployeeHiringDocCommandHandler(
            ILogger<UpdateEmployeeHiringDocCommandHandler> logger,
            IUnitOfWork unitOfWork,
            IWebHostEnvironment env)
        {
            _logger = logger;
            _unitOfWork = unitOfWork;
            _env = env;
        }

        public async Task<EmployeeHiringDocDto> Handle(UpdateEmployeeHiringDocCommand request, CancellationToken cancellationToken)
        {
            var oldEntity = await _unitOfWork.Repository<EmployeeHiringDoc>()
                .Query(ehd => ehd.Id == request.Id)
                .FirstOrDefaultAsync();

            if (oldEntity is null)
            {
                _logger.LogError("EmployeeHiringDoc With Id {Id} Not Found", request.Id);
                throw new NotFoundException("EmployeeHiringDoc is not found");
            }

            // A "not needed" doc record has no stored file: drop the old one when
            // switching, otherwise upload the replacement.
            string filePath;
            if (request.NoNeed)
            {
                if (!string.IsNullOrWhiteSpace(oldEntity.FilePath))
                    DocumentSetting.DeleteFile(oldEntity.FilePath);
                filePath = string.Empty;
            }
            else
            {
                filePath = DocumentSetting.UploadFile(request.File, "employee-hiring-docs");

                if (!string.IsNullOrWhiteSpace(oldEntity.FilePath))
                    DocumentSetting.DeleteFile(oldEntity.FilePath);
            }

            UpdateEmployeeHiringDocCommand.ToEntity(request, ref oldEntity, filePath);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to Update EmployeeHiringDoc");
                throw new Exception("Failed to Update EmployeeHiringDoc");
            }

            return EmployeeHiringDocDto.FromEntity(oldEntity);
        }
    }
}
