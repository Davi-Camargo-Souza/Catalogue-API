namespace Catalogue.Domain.Exceptions;

public class InvalidEntityStateException : DomainException
{
    public InvalidEntityStateException(Enum errorCode, string message) : base(errorCode, message)
    {
    }
}