namespace Catalogue.Domain.Interfaces;

public interface IUnitOfWork
{
    Task CommitAsync();
}