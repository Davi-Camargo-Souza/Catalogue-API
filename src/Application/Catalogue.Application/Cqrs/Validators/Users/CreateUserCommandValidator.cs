using Catalogue.Application.Cqrs.Commands.Users.CreateUser;
using Catalogue.Domain.ValueObjects.Users;
using FluentValidation;

namespace Catalogue.Application.Cqrs.Validators.Users;

public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
{
    public CreateUserCommandValidator()
    {
        RuleFor(x => x.Username)
            .Custom((value, context) =>
            {
                var error = Username.Validate(value);

                if (error is not null) 
                    context.AddFailure(nameof(value), error.Message);
            });

        RuleFor(x => x.Email)
            .Custom((value, context) =>
            {
                var error = Email.Validate(value);
                
                if  (error is not null)
                    context.AddFailure(nameof(value), error.Message);
            });

        RuleFor(x => x.Password)
            .Custom((value, context) =>
            {
                var error = Password.Validate(value);
                
                if (error is not null)
                    context.AddFailure(nameof(value), error.Message);
            });
    }
}