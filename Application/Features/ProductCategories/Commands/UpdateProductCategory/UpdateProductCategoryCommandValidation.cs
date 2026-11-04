using FluentValidation;

namespace BrilliantSystem.Application.Features.ProductCategories.Commands.UpdateProductCategory
{
    public class UpdateProductCategoryCommandValidation : AbstractValidator<UpdateProductCategoryCommand>
    {
        public UpdateProductCategoryCommandValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Category name is required.")
                .MaximumLength(100).WithMessage("Category name must not exceed 100 characters.");

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Category ID is required.");

            RuleFor(x => x.BrandId)
                .NotEmpty().WithMessage("Brand is required.");
        }
    }
}
