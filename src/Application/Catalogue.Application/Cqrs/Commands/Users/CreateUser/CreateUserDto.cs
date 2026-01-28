namespace Catalogue.Application.Cqrs.Commands.Users.CreateUser;

public class CreateUserDto
{
    protected CreateUserDto(){}

    public CreateUserDto(Guid userId)
    {
        UserId = userId;
    }
    
    public Guid UserId { get; set; }
}