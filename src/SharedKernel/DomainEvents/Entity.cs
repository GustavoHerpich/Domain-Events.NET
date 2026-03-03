namespace SharedKernel.DomainEvents;

public abstract class Entity
{
  private readonly List<IDomainEvent> _domainEvents = [];

  protected Entity(Guid id)
  {
    Id = id;
  }

  protected Entity() { }

  public Guid Id { get; set; }

  public IReadOnlyList<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

  protected void Raise(IDomainEvent domainEvent)
  {
    _domainEvents.Add(domainEvent);
  }

  public void ClearDomainEvents()
  {
    _domainEvents.Clear();
  }
}
