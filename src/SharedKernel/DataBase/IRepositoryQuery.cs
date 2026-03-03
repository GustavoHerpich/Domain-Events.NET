using System.Linq.Expressions;
using SharedKernel.DomainEvents;

namespace SharedKernel.DataBase;

public interface IRepositoryQuery<TEntity>
  where TEntity : Entity
{
  IQueryable<TEntity> Query(bool asNoTracking = true);

  Task<TEntity?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

  Task<bool> AnyAsync(
    Expression<Func<TEntity, bool>> predicate,
    CancellationToken cancellationToken = default
  );
}
