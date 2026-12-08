using Stripe.Payments.Platform.U1234567.Merchants.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U1234567.Shared.Domain.Repositories;

namespace Stripe.Payments.Platform.U1234567.Merchants.Domain.Repositories;

public interface IAccountRepository: IBaseRepository<Account>
{
    Task<Account?> FindAccountByAsync(
        long id,
        CancellationToken cancellationToken);
}