using Catalogue.Domain.Exceptions;

namespace Catalogue.Domain.ValueObjects.Users;

public sealed record Email
{
    public string Value { get; }

    public Email(string value)
    {
        var error = Validate(value);

        if (error is not null)
            throw new InvalidValueObjectException(
                error.Code,
                error.Message
            );

        Value = Normalize(value);
    }

    public static EmailValidationError? Validate(string email)
    {
        if (string.IsNullOrWhiteSpace(email))
            return new EmailValidationError(
                EmailErrorCode.Empty,
                "Email cannot be null or empty"
            );

        email = email.Trim();

        if (email.Contains(' '))
            return new EmailValidationError(
                EmailErrorCode.ContainsSpaces,
                "Email cannot contain spaces"
            );

        var atIndex = email.IndexOf('@');
        if (atIndex <= 0)
            return new EmailValidationError(
                EmailErrorCode.MissingAt,
                "Email must contain '@'"
            );

        if (email.LastIndexOf('@') != atIndex)
            return new EmailValidationError(
                EmailErrorCode.MultipleAt,
                "Email cannot contain more than one '@'"
            );

        var domain = email[(atIndex + 1)..];
        if (domain.Length < 3 || !domain.Contains('.') ||
            domain.StartsWith('.') || domain.EndsWith('.'))
            return new EmailValidationError(
                EmailErrorCode.InvalidDomain,
                "Email domain is invalid"
            );

        return null;
    }

    private static string Normalize(string email)
        => email.Trim().ToLowerInvariant();

    public override string ToString() => Value;

    public sealed record EmailValidationError(
        EmailErrorCode Code,
        string Message
    );

    public enum EmailErrorCode
    {
        Empty,
        ContainsSpaces,
        MissingAt,
        MultipleAt,
        InvalidDomain
    }
}


