using FluentValidation;

namespace BrilliantSystem.Application.Features.Suppliers.Commands.DeleteSupplier
{
    public class DeleteSupplierCommandValidator : AbstractValidator<DeleteSupplierCommand>
    {
        public DeleteSupplierCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty();

        }
    }
}
