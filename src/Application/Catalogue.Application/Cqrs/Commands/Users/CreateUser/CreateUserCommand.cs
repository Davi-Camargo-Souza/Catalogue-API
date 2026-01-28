using Catalogue.Application.Cqrs.Commands.Common;
using Catalogue.Application.Cqrs.Views.Users.CreateUser;

namespace Catalogue.Application.Cqrs.Commands.Users.CreateUser;

public class CreateUserCommand : Command<CreateUserCommandResult, CreateUserDto>
{
    protected CreateUserCommand(){}
    
    public CreateUserCommand(string username, string email, string password)
    {
        Username = username;
        Email = email;
        Password = password;
    }

    public string Username { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
}