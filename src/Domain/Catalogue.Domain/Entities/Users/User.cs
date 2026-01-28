using Catalogue.Domain.Entities.Common;
using Catalogue.Domain.Exceptions;
using Catalogue.Domain.ValueObjects.Users;

namespace Catalogue.Domain.Entities.Users;

public class User : AggregateRoot
{
    protected User(){}
    public User(Username username, Email email, PasswordHash passwordHash)
    {
        Id = Guid.NewGuid();
        CreatedAt = DateTime.UtcNow;
        
        Username = username;
        Email = email;
        PasswordHash = passwordHash;
    }

    protected override void Validate()
    {
    }
    
    public Username Username { get; protected set; }
    public Email Email { get; protected set; }
    public PasswordHash PasswordHash { get; protected set; }
}