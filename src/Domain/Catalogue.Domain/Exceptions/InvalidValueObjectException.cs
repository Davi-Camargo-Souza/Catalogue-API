namespace Catalogue.Domain.Exceptions;

public class InvalidValueObjectException : DomainException
{
    public InvalidValueObjectException(Enum errorCode, string message) : base(errorCode, message)
    {
    }
}