using FluentValidation;

namespace BrilliantSystem.Application.Features.Brands.Commands.CreateBrand
{
    public class CreateBrandCommandValidator : AbstractValidator<CreateBrandCommand>
    {
        public CreateBrandCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Brand name is required.")
                .MaximumLength(100).WithMessage("Brand name cannot exceed 100 characters.");
            RuleFor(x => x.SectorId)
                .NotEmpty().WithMessage("Sector ID is required.");
        }
    }
}
