using Catalogue.Domain.Exceptions;
using Catalogue.Domain.Interfaces.Security;

namespace Catalogue.Domain.ValueObjects.Users;

public sealed record PasswordHash
{
    public string Value { get; }

    private PasswordHash(string value)
    {
        Value = value;
    }

    public static PasswordHash Create(string rawPassword, IPasswordHasher hasher)
    {
        if (string.IsNullOrWhiteSpace(rawPassword))
            throw new InvalidValueObjectException(
                PasswordErrorCode.Empty,
                "Password cannot be empty"
            );

        var hash = hasher.Hash(rawPassword);
        return new PasswordHash(hash);
    }

    public bool Verify(string rawPassword, IPasswordHasher hasher)
        => hasher.Verify(rawPassword, Value);
    
    public static PasswordHash FromHash(string hash)
        => new(hash);

    public override string ToString() => "[PROTECTED]";

    private enum PasswordErrorCode
    {
        Empty
    }
}