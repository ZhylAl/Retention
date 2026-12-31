using System.ComponentModel.DataAnnotations;
using FluentValidation;
using Retention.Application.Customers.Dtos;

namespace Retention.Application.Customers.Commands;

public sealed class CustomerProfileValidator : AbstractValidator<CustomerProfile>
{
    public CustomerProfileValidator()
    {
        RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.LastName).NotEmpty().MaximumLength(100);
        RuleFor(x => x.Address).NotEmpty().MaximumLength(500);

        RuleFor(x => x.DateOfBirth)
            .NotEmpty()
            .LessThanOrEqualTo(_ => DateOnly.FromDateTime(DateTime.UtcNow));

        RuleFor(x => x)
            .Must(x => !string.IsNullOrWhiteSpace(x.Email) ||
                       !string.IsNullOrWhiteSpace(x.PhoneNumber))
            .WithMessage("Provide an email address or a phone number.")
            .OverridePropertyName("Contact");

        RuleFor(x => x.Email)
            .MaximumLength(254)
            .EmailAddress()
            .When(x => !string.IsNullOrWhiteSpace(x.Email), ApplyConditionTo.CurrentValidator);

        RuleFor(x => x.PhoneNumber)
            .MaximumLength(32)
            .Must(phone => new PhoneAttribute().IsValid(phone))
            .WithMessage("Invalid phone number.")
            .When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber), ApplyConditionTo.CurrentValidator);

        RuleFor(x => x.MaritalStatus).IsInEnum();
    }
}
