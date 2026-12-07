using FluentValidation;

namespace BrilliantSystem.Application.Features.Brands.Commands.UpdateBrand
{
    public class UpdateBrandCommandValidation : AbstractValidator<UpdateBrandCommand>
    {
        public UpdateBrandCommandValidation()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Brand name is required.")
                .MaximumLength(100).WithMessage("Brand name must not exceed 100 characters.");
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Brand ID is required.");
            RuleFor(x => x.SectorId)
                .NotEmpty().WithMessage("Sector is required.");
        }
    }
}
