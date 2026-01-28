using Catalogue.Application.Cqrs.Interfaces;
using Catalogue.Application.Cqrs.Views.Users.CreateUser;
using Catalogue.Domain.Entities.Users;
using Catalogue.Domain.Interfaces;
using Catalogue.Domain.Interfaces.Repositories;
using Catalogue.Domain.Interfaces.Security;
using Catalogue.Domain.ValueObjects.Users;
using MediatR;

namespace Catalogue.Application.Cqrs.Commands.Users.CreateUser;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, CreateUserCommandResult>
{
    private readonly IUserRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPasswordHasher _passwordHasher;
    
    public CreateUserCommandHandler(IUserRepository repository, IUnitOfWork unitOfWork, IPasswordHasher passwordHasher)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _passwordHasher = passwordHasher;
    }
    
    public async Task<CreateUserCommandResult> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var username = new Username(request.Username);
        var email = new Email(request.Email);
        var password = new Password(request.Password);
        
        var passwordHash = PasswordHash.Create(password.Value, _passwordHasher);
        
        var newUser = new User(username, email, passwordHash);
        await _repository.AddAsync(newUser);
        await _unitOfWork.CommitAsync();
        
        var userDto = new CreateUserDto(newUser.Id);
        var result = new CreateUserCommandResult(true, userDto, null);
        return result;
    }
}