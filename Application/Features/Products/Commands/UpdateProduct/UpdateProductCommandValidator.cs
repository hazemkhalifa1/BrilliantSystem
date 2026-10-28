using BrilliantSystem.Domain.Enums;
using FluentValidation;

namespace BrilliantSystem.Application.Features.Products.Commands;

public sealed class UpdateProductCommandValidator : AbstractValidator<UpdateProductCommand>
{
    public UpdateProductCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Product id is required.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Product name is required.")
            .MaximumLength(250).WithMessage("Product name must not exceed 250 characters.");

        RuleFor(x => x.ExternalCode)
            .NotEmpty().WithMessage("External code is required.")
            .MaximumLength(250).WithMessage("External code must not exceed 250 characters.");

        RuleFor(x => x.InternalCode)
            .NotEmpty().WithMessage("Internal code is required.")
            .MaximumLength(250).WithMessage("Internal code must not exceed 250 characters.");

        RuleFor(x => x.PurchasePrice)
            .GreaterThanOrEqualTo(0).WithMessage("Purchase price must not be negative.");

        RuleFor(x => x.SellingPrice)
            .GreaterThan(0).WithMessage("Selling price must be greater than zero.");

        RuleFor(x => x.BrandId)
            .NotEmpty().WithMessage("Brand id is required.");

        RuleFor(x => x.ProductType)
            .NotEmpty().WithMessage("Product type is required.")
            .Must(value => Enum.TryParse(typeof(ProductType), value, out _))
            .WithMessage("Invalid product type.");
    }
}
