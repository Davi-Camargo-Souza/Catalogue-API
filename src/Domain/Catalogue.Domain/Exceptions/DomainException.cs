using System.Text.RegularExpressions;

namespace Catalogue.Domain.Exceptions;

public abstract partial class DomainException : Exception
{
    public string ErrorCode { get; }
    
    protected DomainException(Enum errorCode, string message)
        : base(message)
    {
        ErrorCode = ToUpperSnakeCase(errorCode);
    }
    
    private static string ToUpperSnakeCase(Enum value)
    {
        var name = value.ToString();
        return ErrorCodeRegex().Replace(name, "$1_$2")
            .ToUpperInvariant();
    }

    [GeneratedRegex("([a-z])([A-Z])")]
    private static partial Regex ErrorCodeRegex();
}