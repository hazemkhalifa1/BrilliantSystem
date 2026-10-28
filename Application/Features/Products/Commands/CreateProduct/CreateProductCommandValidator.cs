using BrilliantSystem.Domain.Enums;
using FluentValidation;

namespace BrilliantSystem.Application.Features.Products.Commands
{
    public class CreateProductCommandValidator : AbstractValidator<CreateProductCommand>
    {
        public CreateProductCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Product name is required.")
                .MaximumLength(250).WithMessage("Product name must not exceed 250 characters.");
            RuleFor(x => x.ExternalCode)
                .NotEmpty().WithMessage("External code is required.")
                .MaximumLength(250).WithMessage("External code must not exceed 250 characters.");
            RuleFor(x => x.PurchasePrice)
                .GreaterThanOrEqualTo(0).WithMessage("Purchase price must not be negative.");
            RuleFor(x => x.SellingPrice)
                .GreaterThan(0).WithMessage("Selling price must be greater than zero.");
            RuleFor(x => x.InternalCode)
                .NotEmpty().WithMessage("Internal code is required.")
                .MaximumLength(250).WithMessage("Internal code must not exceed 250 characters.");
            RuleFor(x => x.BrandId)
                .NotEmpty().WithMessage("Brand ID is required.");
            RuleFor(x => x.ProductType)
                .NotEmpty().Must((x, value) => Enum.TryParse<ProductType>(value, out _))
                .WithMessage("Product type is required.");
        }
    }
}
