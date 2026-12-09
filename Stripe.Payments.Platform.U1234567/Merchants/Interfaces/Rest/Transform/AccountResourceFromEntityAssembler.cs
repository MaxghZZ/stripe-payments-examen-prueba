using Stripe.Payments.Platform.U1234567.Merchants.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U1234567.Merchants.Interfaces.Rest.Resources;

namespace Stripe.Payments.Platform.U1234567.Merchants.Interfaces.Rest.Transform;

public static class AccountResourceFromEntityAssembler
{
    public static AccountResource ToResourceFromEntity(Account account)
    {
            return new AccountResource(
                account.Id,
                account.BusinessName,
                new TaxIdentityResource(
                    account.TaxIdentity.TaxId,
                    account.TaxIdentity.CountryCode),
                account.AccountStatus.ToString(),
                new MoneyResource(
                    account.TotalProcessedPayment.Amount,
                    account.TotalProcessedPayment.Currency),
                account.LastTransactionDate);
    }
}