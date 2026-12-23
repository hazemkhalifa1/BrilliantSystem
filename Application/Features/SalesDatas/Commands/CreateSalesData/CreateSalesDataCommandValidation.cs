using FluentValidation;

namespace BrilliantSystem.Application.Features.SalesDatas.Commands.CreateSalesData
{
    public class CreateSalesDataCommandValidation : AbstractValidator<CreateSalesDataCommand>
    {
        public CreateSalesDataCommandValidation()
        {
            RuleForEach(x => x.ContactPeople).ChildRules(cp =>
            {
                cp.RuleFor(x => x.Name).NotEmpty().WithMessage("Contact Person Name Is Required");
                cp.RuleFor(x => x.Title).NotEmpty().WithMessage("Contact Person Job Is Required");
                cp.RuleFor(x => x.PhoneNumber).NotEmpty().WithMessage("Contact Person Phone Number Is Required");
            });
            RuleFor(x => x.FactoryName).NotEmpty().WithMessage("Factory Name Is Required");
            RuleFor(x => x.FactoryStatus).NotEmpty().WithMessage("Factory Status Is Required");
            RuleFor(x => x.FactoryType).NotEmpty().WithMessage("Factory Type Is Required");
            RuleFor(x => x.Location).NotEmpty().WithMessage("Factory Location Is Required");
            RuleFor(x => x.Question).NotEmpty().WithMessage("Factory Question Is Required");
        }
    }
}
