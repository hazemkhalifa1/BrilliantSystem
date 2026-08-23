using FluentValidation;

namespace BrilliantSystem.Application.Features.HiringDocs.Queries.GetHiringDocById
{
    public class GetHiringDocByIdQueryValidation : AbstractValidator<GetHiringDocByIdQuery>
    {
        public GetHiringDocByIdQueryValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        }
    }
}
