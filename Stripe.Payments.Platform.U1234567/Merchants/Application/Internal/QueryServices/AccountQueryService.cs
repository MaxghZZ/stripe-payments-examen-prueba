using Stripe.Payments.Platform.U1234567.Merchants.Application.QueryServices;
using Stripe.Payments.Platform.U1234567.Merchants.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U1234567.Merchants.Domain.Model.Queries;
using Stripe.Payments.Platform.U1234567.Merchants.Domain.Repositories;

namespace Stripe.Payments.Platform.U1234567.Merchants.Application.Internal.QueryServices;

public class AccountQueryService(IAccountRepository accountRepository)
 : IAccountQueryService
{
    public async Task<IEnumerable<Account>> Handle(
        GetAllAccountsQuery query,
        CancellationToken cancellationToken
    )
    {
        return await accountRepository.ListAsNoTrackingAsync(cancellationToken);
        // para leer las cuentas sin que EF COre las siga para modificarlas.
    }
}

// recibe las queries y utiliza 'iAccountRepository' para obtener los datos