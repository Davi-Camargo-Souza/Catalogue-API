using Catalogue.Application.Cqrs.Commands.Common;
using Catalogue.Application.Cqrs.Queries.Common;
using Catalogue.Application.Cqrs.Views.Common;

namespace Catalogue.Application.Cqrs.Interfaces;

public interface IMediatorHandler
{
    Task<TResult> SendCommand<TResult, TData>(Command<TResult, TData> command) 
        where TResult : CommandResult<TData>;
        
    Task<TView> SendQuery<TView>(Query<TView> query) 
        where TView : View;
}