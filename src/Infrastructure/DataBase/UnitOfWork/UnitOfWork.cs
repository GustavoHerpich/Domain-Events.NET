using Application.Abstractions.UnitOfWork;
using Infrastructure.DataBase.Context;
using Infrastructure.DomainEvents;
using SharedKernel.DomainEvents;
using SharedKernel.Result;

namespace Infrastructure.DataBase.UnitOfWork;

internal class UnitOfWork(
  ApplicationDbContext context,
  IDomainEventsDispatcher domainEventsDispatcher
) : IUnitOfWork
{
  public async Task<Result<int>> SaveChangesAsync()
  {
    var result = await context.SaveChangesAsync();

    await PublishDomainEventsAsync();

    return result;
  }

  private async Task PublishDomainEventsAsync()
  {
    var domainEvents = context
      .ChangeTracker.Entries<Entity>()
      .Select(entry => entry.Entity)
      .SelectMany(entity =>
      {
        IReadOnlyList<IDomainEvent> domainEvents = entity.DomainEvents;
        entity.ClearDomainEvents();
        return domainEvents;
      })
      .ToList();

    await domainEventsDispatcher.DispatchAsync(domainEvents);
  }
}
