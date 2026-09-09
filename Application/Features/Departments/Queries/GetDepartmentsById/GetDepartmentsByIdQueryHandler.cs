using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Departments.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Departments.Queries.GetDepartmentsById
{
    public class GetDepartmentsByIdQueryHandler : IQueryHandler<GetDepartmentsByIdQuery, DepartmentDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetDepartmentsByIdQueryHandler> _logger;

        public GetDepartmentsByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetDepartmentsByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<DepartmentDto> Handle(GetDepartmentsByIdQuery request, CancellationToken cancellationToken)
        {
            var department = await _unitOfWork.Repository<Department>()
                .Query(d => d.Id == request.Id)
                .Select(DepartmentDto.ToDto)
                .FirstOrDefaultAsync(cancellationToken);

            if (department is null)
            {
                _logger.LogError("The Department with id {Id} is not found", request.Id);
                throw new NotFoundException($"The Department with id {request.Id} is not found");
            }

            return department;
        }
    }
}
