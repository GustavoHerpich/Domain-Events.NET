using System.Linq.Expressions;
using Infrastructure.DataBase.Context;
using Microsoft.EntityFrameworkCore;
using SharedKernel.DataBase;
using SharedKernel.DomainEvents;

namespace Infrastructure.DataBase.Base;

internal class RepositoryQuery<TEntity>(ApplicationDbContext context) : IRepositoryQuery<TEntity>
  where TEntity : Entity
{
  private readonly DbSet<TEntity> _dbSet = context.Set<TEntity>();

  public IQueryable<TEntity> Query(bool asNoTracking = true) =>
    asNoTracking ? _dbSet.AsNoTracking() : _dbSet;

  public Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
  {
    if (id == Guid.Empty)
    {
      return Task.FromResult<TEntity?>(default);
    }

    return Query().FirstOrDefaultAsync(entity => entity.Id == id, cancellationToken);
  }

  public Task<bool> AnyAsync(
    Expression<Func<TEntity, bool>> predicate,
    CancellationToken cancellationToken = default
  )
  {
    ArgumentNullException.ThrowIfNull(predicate);

    return Query().AnyAsync(predicate, cancellationToken);
  }
}
