using FluentValidation;

namespace BrilliantSystem.Application.Features.Brands.Commands.DeleteBrand
{
    public class DeleteBrandCommandValidation : AbstractValidator<DeleteBrandCommand>
    {
        public DeleteBrandCommandValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Brand Id is required.");
        }
    }
}
