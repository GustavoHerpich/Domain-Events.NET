using SharedKernel.DomainEvents;

namespace SharedKernel.DataBase;

public interface IRepositoryCommand<in TEntity>
  where TEntity : Entity
{
  Task AddAsync(TEntity entity, CancellationToken cancellationToken = default);

  Task AddRangeAsync(IEnumerable<TEntity> entities, CancellationToken cancellationToken = default);

  void Update(TEntity entity);

  void Remove(TEntity entity);
}
