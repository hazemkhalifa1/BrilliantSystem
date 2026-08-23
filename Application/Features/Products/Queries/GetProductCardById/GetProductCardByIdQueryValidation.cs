using FluentValidation;

namespace BrilliantSystem.Application.Features.Products.Queries.GetProductCardById
{
    public class GetProductCardByIdQueryValidation : AbstractValidator<GetProductCardByIdQuery>
    {
        public GetProductCardByIdQueryValidation()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Product Id is required.");
        }
    }
}
