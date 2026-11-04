using FluentValidation;

namespace BrilliantSystem.Application.Features.ProductCategories.Commands.DeleteProductCategory
{
    public class DeleteProductCategoryValidation : AbstractValidator<DeleteProductCategoryCommand>
    {
        public DeleteProductCategoryValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Category Id is required.");
        }
    }
}
