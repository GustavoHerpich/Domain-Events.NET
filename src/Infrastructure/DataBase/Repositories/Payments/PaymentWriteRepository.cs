using Domain.Abstractions.DataBase.Payments;
using Domain.Entities.Payments;
using Infrastructure.DataBase.Base;
using Infrastructure.DataBase.Context;

namespace Infrastructure.DataBase.Repositories.Payments;

internal sealed class PaymentWriteRepository(ApplicationDbContext context)
  : RepositoryCommand<Payment>(context),
    IPaymentWriteRepository { }
