using FluentValidation;

namespace BrilliantSystem.Application.Features.Suppliers.Commands.CreateSupplier
{
    public class CreateSupplierCommandValidator : AbstractValidator<CreateSupplierCommand>
    {
        public CreateSupplierCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Email).EmailAddress().NotEmpty().MaximumLength(150);
            RuleFor(x => x.SupplierType).NotEmpty().IsInEnum();
            RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(20);

        }
    }
}
