using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos;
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

            var uploadsFolder = Path.Combine(_env.WebRootPath, "uploads", "employee-hiring-docs");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueName = $"{Guid.NewGuid()}{Path.GetExtension(request.File.FileName)}";
            var filePath = Path.Combine(uploadsFolder, uniqueName);

            await using var stream = new FileStream(filePath, FileMode.Create);
            await request.File.CopyToAsync(stream, cancellationToken);

            UpdateEmployeeHiringDocCommand.ToEntity(request, ref oldEntity, $"/uploads/employee-hiring-docs/{uniqueName}");

            var result = await _unitOfWork.CompleteAsync(cancellationToken);

            if (result <= 0)
            {
                _logger.LogError("Failed to Update EmployeeHiringDoc");
                throw new Exception("Failed to Update EmployeeHiringDoc");
            }

            return EmployeeHiringDocDto.ToDto.Compile()(oldEntity);
        }
    }
}
