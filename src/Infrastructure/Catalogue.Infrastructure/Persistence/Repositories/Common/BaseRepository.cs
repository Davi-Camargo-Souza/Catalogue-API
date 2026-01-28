using Catalogue.Domain.Entities.Common;
using Catalogue.Domain.Interfaces.Repositories;
using Catalogue.Infrastructure.Persistence.Context;
using Microsoft.EntityFrameworkCore;

namespace Catalogue.Infrastructure.Persistence.Repositories.Common;

public abstract class BaseRepository<TAggregate> : IRepository<TAggregate>
    where TAggregate : AggregateRoot
{
    protected readonly DbSet<TAggregate> _dbSet;

    protected BaseRepository(AppDbContext context)
    {
        _dbSet = context.Set<TAggregate>();
    }

    public virtual async Task<TAggregate?> GetByIdAsync(int id)
    {
        return await _dbSet.FindAsync(id);
    }

    public virtual async Task AddAsync(TAggregate aggregate)
    {
        await _dbSet.AddAsync(aggregate);
    }

    public virtual Task UpdateAsync(TAggregate aggregate)
    {
        _dbSet.Update(aggregate);
        return Task.CompletedTask;
    }

    public virtual Task RemoveAsync(TAggregate aggregate)
    {
        _dbSet.Remove(aggregate);
        return Task.CompletedTask;
    }
}