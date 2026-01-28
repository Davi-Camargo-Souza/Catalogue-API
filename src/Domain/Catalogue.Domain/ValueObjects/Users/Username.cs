using System.Text.RegularExpressions;
using Catalogue.Domain.Exceptions;

namespace Catalogue.Domain.ValueObjects.Users;

public sealed partial record Username
{
    public string Value { get; }
    
    public Username(string value)
    {
        var error = Validate(value);

        if (error is not null)
            throw new InvalidValueObjectException(
                error.Code,
                error.Message
            );

        Value = Normalize(value);
    }

    private static string Normalize(string username)
        => username.Trim();

    public override string ToString() => Value;
    
    public static UsernameValidationError? Validate(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return new(UsernameErrorCode.Empty, "Username cannot be null or empty");

        username = username.Trim();

        if (username.Length < 3)
            return new(UsernameErrorCode.TooShort, "Username must be at least 3 characters");

        if (username.Length > 20)
            return new(UsernameErrorCode.TooLong, "Username cannot exceed 20 characters");

        if (username.Contains(' '))
            return new(UsernameErrorCode.ContainsSpaces, "Username cannot contain spaces");

        if (!UsernameRegex().IsMatch(username))
            return new(UsernameErrorCode.InvalidCharacters,
                "Username can contain only letters, numbers, '.' and '_'");

        if (username.StartsWith('.') || username.StartsWith('_') ||
            username.EndsWith('.') || username.EndsWith('_'))
            return new(UsernameErrorCode.InvalidEdgeCharacter,
                "Username cannot start or end with '.' or '_'");

        return null;
    }
    
    public sealed record UsernameValidationError(
        UsernameErrorCode Code,
        string Message
    );  
    
    public enum UsernameErrorCode
    {
        Empty,
        TooShort,
        TooLong,
        ContainsSpaces,
        InvalidCharacters,
        InvalidEdgeCharacter
    }

    [GeneratedRegex(@"^[a-zA-Z0-9._]+$")]
    private static partial Regex UsernameRegex();
}