using FluentValidation;

namespace BrilliantSystem.Application.Features.Shifts.Queries.GetShiftsById
{
    public class GetShiftsByIdQueryValidation : AbstractValidator<GetShiftsByIdQuery>
    {
        public GetShiftsByIdQueryValidation()
        {
            RuleFor(x => x.Id).NotEmpty();
        }
    }
}
