using FluentValidation;

namespace BrilliantSystem.Application.Features.Warehouses.Commands;

public sealed class DeleteWarehouseCommandValidator : AbstractValidator<DeleteWarehouseCommand>
{
    public DeleteWarehouseCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Warehouse id is required.");
    }
}
