using FluentValidation;

namespace BrilliantSystem.Application.Features.Departments.Queries.GetDepartmentsById
{
    public class GetDepartmentsByIdQueryValidation : AbstractValidator<GetDepartmentsByIdQuery>
    {
        public GetDepartmentsByIdQueryValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
