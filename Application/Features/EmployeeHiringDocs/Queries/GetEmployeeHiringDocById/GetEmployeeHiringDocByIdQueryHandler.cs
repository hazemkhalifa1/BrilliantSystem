using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Common.Exceptions;
using BrilliantSystem.Application.Features.EmployeeHiringDocs.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.EmployeeHiringDocs.Queries.GetEmployeeHiringDocById
{
    public class GetEmployeeHiringDocByIdQueryHandler : IQueryHandler<GetEmployeeHiringDocByIdQuery, EmployeeHiringDocDto>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetEmployeeHiringDocByIdQueryHandler> _logger;

        public GetEmployeeHiringDocByIdQueryHandler(IUnitOfWork unitOfWork, ILogger<GetEmployeeHiringDocByIdQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<EmployeeHiringDocDto> Handle(GetEmployeeHiringDocByIdQuery request, CancellationToken cancellationToken)
        {
            var employeeHiringDoc = _unitOfWork.Repository<EmployeeHiringDoc>()
                .Query(ehd => ehd.Id == request.Id)
                .AsNoTracking()
                .Select(EmployeeHiringDocDto.ToDto)
                .FirstOrDefault();

            if (employeeHiringDoc == null)
            {
                _logger.LogWarning("EmployeeHiringDoc with Id : {Id} NotFound", request.Id);
                throw new NotFoundException("EmployeeHiringDoc Not Found");
            }

            return employeeHiringDoc;
        }
    }
}
