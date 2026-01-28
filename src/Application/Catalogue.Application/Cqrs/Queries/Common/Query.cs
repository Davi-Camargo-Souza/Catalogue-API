using Catalogue.Application.Cqrs.Views.Common;
using MediatR;

namespace Catalogue.Application.Cqrs.Queries.Common;

public abstract class Query<TView> : IRequest<TView> where TView : View
{
    
}