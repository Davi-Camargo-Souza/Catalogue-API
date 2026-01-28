using MediatR;

namespace Catalogue.Application.Cqrs.Commands.Common;

public abstract class Command<TResult, TData> : IRequest<TResult> where TResult : CommandResult<TData>
{
    public Guid CommandId { get; }
    public DateTime Timestamp { get; }

    protected Command()
    {
        CommandId = Guid.NewGuid();
        Timestamp = DateTime.UtcNow;
    }
}