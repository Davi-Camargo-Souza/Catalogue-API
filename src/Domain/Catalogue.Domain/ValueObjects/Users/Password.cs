using System.Text.RegularExpressions;
using Catalogue.Domain.Exceptions;

namespace Catalogue.Domain.ValueObjects.Users;

public sealed record Password
{
    public string Value { get; }

    public Password(string value)
    {
        var error = Validate(value);

        if (error is not null)
            throw new InvalidValueObjectException(
                error.Code,
                error.Message
            );

        Value = value;
    }

    public static PasswordValidationError? Validate(string password)
    {
        if (string.IsNullOrWhiteSpace(password))
            return new(PasswordErrorCode.Empty, "Password cannot be null or empty");

        if (password.Length < 8)
            return new(PasswordErrorCode.TooShort, "Password must be at least 8 characters");

        if (!Regex.IsMatch(password, @"[A-Za-z]"))
            return new(PasswordErrorCode.MissingLetter, "Password must contain at least one letter");

        if (!Regex.IsMatch(password, @"\d"))
            return new(PasswordErrorCode.MissingNumber, "Password must contain at least one number");

        if (!Regex.IsMatch(password, @"[^A-Za-z0-9]"))
            return new(PasswordErrorCode.MissingEspecialCharacter,
                "Password must contain at least one special character");

        return null;
    }

    public override string ToString() => "********";

    public sealed record PasswordValidationError(
        PasswordErrorCode Code,
        string Message
    );

    public enum PasswordErrorCode
    {
        Empty,
        TooShort,
        MissingLetter,
        MissingNumber,
        MissingEspecialCharacter
    }
}