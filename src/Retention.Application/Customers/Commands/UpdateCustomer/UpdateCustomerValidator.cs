using FluentValidation;

namespace Retention.Application.Customers.Commands.UpdateCustomer;

public sealed class UpdateCustomerValidator : AbstractValidator<UpdateCustomerCommand>
{
    public UpdateCustomerValidator(CustomerProfileValidator profileValidator)
    {
        RuleFor(x => x.Profile)
            .NotNull()
            .SetValidator(profileValidator)
            .OverridePropertyName(string.Empty);
    }
}
