using Catalogue.Application.Cqrs.Commands.Common;
using Catalogue.Application.Cqrs.Interfaces;
using Catalogue.Application.Cqrs.Queries.Common;
using Catalogue.Application.Cqrs.Views.Common;
using MediatR;

namespace Catalogue.Application.Cqrs;

public class MediatorHandler : IMediatorHandler
{
    private readonly IMediator _mediator;

    public MediatorHandler(IMediator mediator)
    {
        _mediator = mediator;
    }

    public Task<TResult> SendCommand<TResult, TData>(
        Command<TResult, TData> command)
        where TResult : CommandResult<TData>
    {
        return _mediator.Send(command);
    }

    public Task<TView> SendQuery<TView>(
        Query<TView> query)
        where TView : View
    {
        return _mediator.Send(query);
    }
}