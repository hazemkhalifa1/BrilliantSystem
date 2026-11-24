using FluentValidation;

namespace BrilliantSystem.Application.Features.SalesDatas.Commands.CreateSalesData
{
    public class CreateSalesDataCommandValidation : AbstractValidator<CreateSalesDataCommand>
    {
        public CreateSalesDataCommandValidation()
        {
            RuleFor(x => x.AdminName).NotEmpty().WithMessage("Admin Name Is Required");
            RuleFor(x => x.AdminJob).NotEmpty().WithMessage("Admin Job Is Required");
            RuleFor(x => x.AdminPhoneNum).NotEmpty().WithMessage("Admin Phone Number Is Required");
            RuleFor(x => x.FactoryName).NotEmpty().WithMessage("Factory Name Is Required");
            RuleFor(x => x.FactoryStatus).NotEmpty().WithMessage("Factory Status Is Required");
            RuleFor(x => x.FactoryType).NotEmpty().WithMessage("Factory Type Is Required");
            RuleFor(x => x.Location).NotEmpty().WithMessage("Factory Location Is Required");
            RuleFor(x => x.Question).NotEmpty().WithMessage("Factory Question Is Required");
        }
    }
}
