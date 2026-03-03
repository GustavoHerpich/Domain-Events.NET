using Domain.Entities.Payments;
using SharedKernel.DataBase;

namespace Domain.Abstractions.DataBase.Payments;

public interface IPaymentWriteRepository : IRepositoryCommand<Payment> { }
