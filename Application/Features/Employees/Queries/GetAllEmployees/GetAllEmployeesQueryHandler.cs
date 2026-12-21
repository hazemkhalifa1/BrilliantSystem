using BrilliantSystem.Application.Common;
using BrilliantSystem.Application.Features.Employees.Dtos;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetAllEmployees
{
    public class GetAllEmployeesQueryHandler : IQueryHandler<GetAllEmployeesQuery, PagedResult<EmployeeDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<GetAllEmployeesQueryHandler> _logger;

        public GetAllEmployeesQueryHandler(IUnitOfWork unitOfWork, ILogger<GetAllEmployeesQueryHandler> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<PagedResult<EmployeeDto>> Handle(GetAllEmployeesQuery request, CancellationToken cancellationToken)
        {
            var search = request.Search?.Trim();

            var query = _unitOfWork.Repository<Employee>()
                                   .Query(e => ((request.EmployeeType == 0 || request.EmployeeType == null) || e.EmployeeType == request.EmployeeType)
                                          && (string.IsNullOrEmpty(search) ||
                                          e.Name.Contains(search) ||
                                          e.EmployeeCode.ToString().Contains(search) ||
                                          e.Email.Contains(search) ||
                                          e.TitleSpec.Contains(search) ||
                                          e.CompanyPhoneNumber.Contains(search) ||
                                          e.PersonalPhoneNumber.Contains(search) ||
                                          e.Department.Name.Contains(search))
                                       && (!request.DepartmentId.HasValue || e.DepartmentId == request.DepartmentId.Value)
                                       && (!request.Status.HasValue || e.Status == request.Status.Value))
                                   .AsNoTracking();

            // DocumentStatus is computed: an employee is complete when every hiring doc
            // required by the doc type is present in EmployeeHiringDocs.
            if (request.DocumentStatus.HasValue)
            {
                query = request.DocumentStatus.Value
                    ? query.Where(e => !e.HiringDocType.HiringDocs
                        .Any(hd => !e.EmployeeHiringDocs.Any(ehd => ehd.HiringDocId == hd.Id)))
                    : query.Where(e => e.HiringDocType.HiringDocs
                        .Any(hd => !e.EmployeeHiringDocs.Any(ehd => ehd.HiringDocId == hd.Id)));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var desc = request.SortDescending;
            var ordered = request.SortBy switch
            {
                "name" => desc ? query.OrderByDescending(e => e.Name) : query.OrderBy(e => e.Name),
                "employeeCode" => desc ? query.OrderByDescending(e => e.EmployeeCode) : query.OrderBy(e => e.EmployeeCode),
                "level" => desc ? query.OrderByDescending(e => e.Level) : query.OrderBy(e => e.Level),
                "department" => desc ? query.OrderByDescending(e => e.Department.Name) : query.OrderBy(e => e.Department.Name),
                "status" => desc ? query.OrderByDescending(e => e.Status) : query.OrderBy(e => e.Status),
                "hiringDate" => desc ? query.OrderByDescending(e => e.HiringDate) : query.OrderBy(e => e.HiringDate),
                "birthday" => desc ? query.OrderByDescending(e => e.BirthDay) : query.OrderBy(e => e.BirthDay),
                "salary" => desc ? query.OrderByDescending(e => e.Salary) : query.OrderBy(e => e.Salary),
                "contractRenews" => desc ? query.OrderByDescending(e => e.ContractRenews) : query.OrderBy(e => e.ContractRenews),
                "contractType" => desc ? query.OrderByDescending(e => e.ContractType) : query.OrderBy(e => e.ContractType),
                _ => query.OrderBy(e => e.Name)
            };

            var employees = await ordered
                .Skip((request.Page - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(EmployeeDto.ToDto)
                .ToListAsync(cancellationToken);

            // Legacy rows may hold pasted line breaks in the name.
            employees.ForEach(e => e.NormalizeText());

            return new PagedResult<EmployeeDto>
            {
                Items = employees,
                Page = request.Page,
                PageSize = request.PageSize,
                TotalCount = totalCount
            };
        }


    }
}
