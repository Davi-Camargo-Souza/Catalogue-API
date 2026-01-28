using Catalogue.Domain.Entities.Common;

namespace Catalogue.Domain.Interfaces.Repositories;

public interface IRepository<TAggregate>
    where TAggregate : AggregateRoot
{
    Task<TAggregate?> GetByIdAsync(int id);
    Task AddAsync(TAggregate aggregate);
    Task UpdateAsync(TAggregate aggregate);
    Task RemoveAsync(TAggregate aggregate);
}