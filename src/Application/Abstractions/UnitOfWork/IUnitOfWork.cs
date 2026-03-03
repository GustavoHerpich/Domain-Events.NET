using SharedKernel.Result;

namespace Application.Abstractions.UnitOfWork;

public interface IUnitOfWork
{
  Task<Result<int>> SaveChangesAsync();
}
