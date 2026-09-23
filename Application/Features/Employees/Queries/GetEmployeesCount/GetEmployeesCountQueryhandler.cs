using BrilliantSystem.Application.Common;
using BrilliantSystem.Domain.Entities;
using BrilliantSystem.Domain.Interfaces;

namespace BrilliantSystem.Application.Features.Employees.Queries.GetEmployeesCount
{
    public record GetEmployeesCountQuery : IQuery<int>;
    public class GetEmployeesCountQueryHandler : IQueryHandler<GetEmployeesCountQuery, int>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetEmployeesCountQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<int> Handle(GetEmployeesCountQuery request, CancellationToken cancellationToken)
        => await _unitOfWork.Repository<Employee>().GetCountAsync();
    }
}
