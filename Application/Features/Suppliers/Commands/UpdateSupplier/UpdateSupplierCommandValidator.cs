using BrilliantSystem.Application.Features.Suppliers.Commands.UpdateSupplier;
using FluentValidation;

namespace BrilliantSystem.Application.Features.Suppliers.Commands.CreateSupplier
{
    public class UpdateSupplierCommandValidator : AbstractValidator<UpdateSupplierCommand>
    {
        public UpdateSupplierCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();
            RuleFor(x => x.Name).NotEmpty().MaximumLength(150);
            RuleFor(x => x.Email).EmailAddress().NotEmpty().MaximumLength(150);
            RuleFor(x => x.SupplierType).NotEmpty().IsInEnum();
            RuleFor(x => x.PhoneNumber).NotEmpty().MaximumLength(20);

        }
    }
}
