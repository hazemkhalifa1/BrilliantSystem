using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos;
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
            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "employee-hiring-docs");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueName = $"{Guid.NewGuid():N}_{Path.GetFileName(request.File.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await request.File.CopyToAsync(stream, cancellationToken);

            var entity = CreateEmployeeHiringDocCommand.ToEntity(request, $"/uploads/employee-hiring-docs/{uniqueName}");

            await _unitOfWork.Repository<EmployeeHiringDoc>().AddAsync(entity, cancellationToken);

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Creating EmployeeHiringDoc Failed");
                throw new Exception("Failed to create EmployeeHiringDoc");
            }

            return EmployeeHiringDocDto.ToDto.Compile()(entity);
        }
    }
}
