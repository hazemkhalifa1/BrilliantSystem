using FluentValidation;

namespace BrilliantSystem.Application.Features.Warehouses.Queries;

public sealed class GetWarehouseByIdQueryValidator : AbstractValidator<GetWarehouseByIdQuery>
{
    public GetWarehouseByIdQueryValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Warehouse id is required.");
    }
}
