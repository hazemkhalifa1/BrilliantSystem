using FluentValidation;

namespace BrilliantSystem.Application.Features.BOMLists.Queries.GetBOMListById
{
    public class GetBOMListByIdQueryValidation : AbstractValidator<GetBOMListByIdQuery>
    {
        public GetBOMListByIdQueryValidation()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id is required.");
        }
    }
}
