using FluentValidation;

namespace BrilliantSystem.Application.Features.ExitPermits.Queries.GetExitPermitById
{
    public class GetExitPermitByIdQueryValidation : AbstractValidator<GetExitPermitByIdQuery>
    {
        public GetExitPermitByIdQueryValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        }
    }
}
