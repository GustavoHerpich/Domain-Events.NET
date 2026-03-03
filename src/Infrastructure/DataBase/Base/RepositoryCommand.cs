using Infrastructure.DataBase.Context;
using Microsoft.EntityFrameworkCore;
using SharedKernel.DataBase;
using SharedKernel.DomainEvents;

namespace Infrastructure.DataBase.Base;

internal class RepositoryCommand<TEntity>(ApplicationDbContext context)
  : IRepositoryCommand<TEntity>
  where TEntity : Entity
{
  private readonly DbSet<TEntity> _dbSet = context.Set<TEntity>();

  public Task AddAsync(TEntity entity, CancellationToken cancellationToken = default)
  {
    ArgumentNullException.ThrowIfNull(entity);

    return _dbSet.AddAsync(entity, cancellationToken).AsTask();
  }

  public Task AddRangeAsync(
    IEnumerable<TEntity> entities,
    CancellationToken cancellationToken = default
  )
  {
    ArgumentNullException.ThrowIfNull(entities);

    return _dbSet.AddRangeAsync(entities, cancellationToken);
  }

  public void Update(TEntity entity)
  {
    ArgumentNullException.ThrowIfNull(entity);

    _dbSet.Update(entity);
  }

  public void Remove(TEntity entity)
  {
    ArgumentNullException.ThrowIfNull(entity);

    _dbSet.Remove(entity);
  }
}
