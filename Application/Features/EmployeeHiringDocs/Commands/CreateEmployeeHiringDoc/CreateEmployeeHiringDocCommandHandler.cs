using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos;
using BrilliantSystem.Application.Utitly;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Commands.CreateEmployeeHiringDoc
{
    public class CreateEmployeeHiringDocCommandHandler : IQueryHandler<CreateEmployeeHiringDocCommand, EmployeeHiringDocDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<CreateEmployeeHiringDocCommandHandler> _logger;
        private readonly IWebHostEnvironment _env;

        public CreateEmployeeHiringDocCommandHandler(
            IUnitOfWork unitOfWork,
            ILogger<CreateEmployeeHiringDocCommandHandler> logger,
            IWebHostEnvironment env)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _env = env;
        }

        public async Task<EmployeeHiringDocDto> Handle(CreateEmployeeHiringDocCommand request, CancellationToken cancellationToken)
        {
            var FilePath = DocumentSetting.UploadFile(request.File, "employee-hiring-docs");

            var entity = CreateEmployeeHiringDocCommand.ToEntity(request, FilePath);

            await _unitOfWork.Repository<EmployeeHiringDoc>().AddAsync(entity, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating EmployeeHiringDoc Failed");
                throw new Exception("Failed to create EmployeeHiringDoc");
            }

            return EmployeeHiringDocDto.FromEntity(entity);
        }
    }
}
