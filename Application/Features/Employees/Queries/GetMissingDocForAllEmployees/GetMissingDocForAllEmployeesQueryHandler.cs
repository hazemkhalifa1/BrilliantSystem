using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Enums;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetMissingDocForAllEmployees
{
    public record GetMissingDocForAllEmployeesQuery : IQuery<List<EmployeeWithMissingDocs>>;
    public class GetMissingDocForAllEmployeesQueryHandler : IQueryHandler<GetMissingDocForAllEmployeesQuery, List<EmployeeWithMissingDocs>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetMissingDocForAllEmployeesQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<EmployeeWithMissingDocs>> Handle(GetMissingDocForAllEmployeesQuery request, CancellationToken cancellationToken)
        {
            var result = await _unitOfWork.Repository<Employee>()
                .Query(e => e.Status != EmployeeStatus.Terminated)
                .Select(e => new EmployeeWithMissingDocs
                {
                    Name = e.Name,
                    MissingDocs = e.HiringDocType.HiringDocs
                        .Where(hd => (!e.EmployeeHiringDocs.Any(ehd => ehd.HiringDocId == hd.Id)) & e.Status == EmployeeStatus.Active)
                        .Select(hd => hd.Name)
                        .ToList()
                })
                .ToListAsync(cancellationToken);
            return result;
        }
    }
}
