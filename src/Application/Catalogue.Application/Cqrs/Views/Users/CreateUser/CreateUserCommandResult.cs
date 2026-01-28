using Catalogue.Application.Cqrs.Commands.Common;
using Catalogue.Application.Cqrs.Commands.Users.CreateUser;

namespace Catalogue.Application.Cqrs.Views.Users.CreateUser;

public class CreateUserCommandResult : CommandResult<CreateUserDto>
{
    public CreateUserCommandResult(
        bool success, 
        CreateUserDto? dto,
        string? message = null) : base(success, message, dto){}
}