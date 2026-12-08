using Stripe.Payments.Platform.U1234567.Merchants.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U1234567.Merchants.Domain.Model.Queries;

namespace Stripe.Payments.Platform.U1234567.Merchants.Application.QueryServices;

public interface IAccountQueryService
{
    Task<IEnumerable<Account>> Handle(
        GetAllAccountsQuery query,
        CancellationToken cancellationToken
    );
}

// Define las consultas disponibles para las cuentas