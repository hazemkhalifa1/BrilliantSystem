using FluentValidation;

namespace BrilliantSystem.Application.Features.Brands.Queries.GetBrandById
{
    public class GetBrandByIdQueryValidator : AbstractValidator<GetBrandByIdQuery>
    {
        public GetBrandByIdQueryValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Brand ID must not be empty.");
        }
    }
}
