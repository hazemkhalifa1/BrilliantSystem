using FluentValidation;

namespace BrilliantSystem.Application.Features.Customers.Commands;

public sealed class UpdateCustomerCommandValidator : AbstractValidator<UpdateCustomerCommand>
{
    public UpdateCustomerCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Customer id is required.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Customer name is required.")
            .MaximumLength(100).WithMessage("Customer name must not exceed 100 characters.");

        RuleFor(x => x.Address)
            .MaximumLength(200).WithMessage("Address must not exceed 200 characters.");


        RuleForEach(x => x.ContactPeople).ChildRules(contact =>
        {
            contact.RuleFor(p => p.Name)
                .MaximumLength(100).WithMessage("Contact name must not exceed 100 characters.");
            contact.RuleFor(p => p.Title)
                .MaximumLength(100).WithMessage("Contact title must not exceed 100 characters.");
            contact.RuleFor(p => p.PhoneNumber)
                .MaximumLength(30).WithMessage("Phone number must not exceed 30 characters.");
            contact.RuleFor(p => p.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("A valid email address is required.")
                .MaximumLength(150).WithMessage("Email must not exceed 150 characters.");

        });
    }
}
