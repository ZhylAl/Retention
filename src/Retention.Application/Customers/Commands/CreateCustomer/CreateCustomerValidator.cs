using FluentValidation;

namespace Retention.Application.Customers.Commands.CreateCustomer;

public sealed class CreateCustomerValidator : AbstractValidator<CreateCustomerCommand>
{
    public CreateCustomerValidator(CustomerProfileValidator profileValidator)
    {
        Include(profileValidator);
    }
}
