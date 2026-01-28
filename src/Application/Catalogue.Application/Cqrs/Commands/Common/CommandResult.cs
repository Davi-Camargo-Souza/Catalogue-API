namespace Catalogue.Application.Cqrs.Commands.Common;

public abstract class CommandResult<T>
{
    public bool Success { get; }
    public string? Message { get; }
    public T? Data { get; }

    protected CommandResult(bool success, string? message = null, T? data = default)
    {
        Success = success;
        Message = message;
        Data = data;
    }
}