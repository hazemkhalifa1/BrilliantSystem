using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetEmployeeById
{
    public class GetEmployeeByIdQueryHandler : IQueryHandler<GetEmployeeByIdQuery, EmployeeDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetEmployeeByIdQueryHandler> _logger;

        public GetEmployeeByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetEmployeeByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<EmployeeDto> Handle(GetEmployeeByIdQuery request, CancellationToken cancellationToken)
        {
            var employee = _unitOfWork.Repository<Employee>()
                .Query(e => e.Id == request.Id)
                .AsNoTracking()
                .Select(EmployeeDto.ToDto)
                .FirstOrDefault();

            if (employee == null)
            {
                _logger.LogWarning("Employee with Id : {Id} NotFound", request.Id);
                throw new NotFoundException("Employee Not Found");
            }

            return employee;
        }
    }
}
