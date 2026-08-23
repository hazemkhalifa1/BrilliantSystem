using FluentValidation;

namespace BrilliantSystem.Application.Features.HiringDocTypes.Queries.GetHiringDocTypeById
{
    public class GetHiringDocTypeByIdQueryValidation : AbstractValidator<GetHiringDocTypeByIdQuery>
    {
        public GetHiringDocTypeByIdQueryValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        }
    }
}
