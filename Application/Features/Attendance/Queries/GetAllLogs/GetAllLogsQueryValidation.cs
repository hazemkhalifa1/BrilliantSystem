using FluentValidation;

namespace BrilliantSystem.Application.Features.Attendance.Queries.GetAllLogs
{
    public class GetAllLogsQueryValidation : AbstractValidator<GetAllLogsQuery>
    {
        public GetAllLogsQueryValidation()
        {
            RuleFor(x => x.Page)
                .GreaterThan(0).WithMessage("Page number must be greater than 0.");
            RuleFor(x => x.PageSize)
                .GreaterThan(0).WithMessage("Page size must be greater than 0.");
        }
    }
}
