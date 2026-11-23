using FluentValidation;

namespace BrilliantSystem.Application.Features.ExitPermits.Queries.GetAllExitPermits
{
    public class GetAllExitPermitsQueryValidation : AbstractValidator<GetAllExitPermitsQuery>
    {
        public GetAllExitPermitsQueryValidation()
        {
            RuleFor(x => x.Page).GreaterThan(0).WithMessage("Page must be greater than 0.");
            RuleFor(x => x.PageSize).GreaterThan(0).WithMessage("PageSize must be greater than 0.");
            RuleFor(x => x)
                .Must(x => !x.From.HasValue || !x.To.HasValue || x.From <= x.To)
                .WithMessage("From date must be before or equal to To date.");
        }
    }
}
