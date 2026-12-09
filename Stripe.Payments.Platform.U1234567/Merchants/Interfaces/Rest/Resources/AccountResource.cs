using Stripe.Payments.Platform.U1234567.Merchants.Domain.Model.ValueObjects;

namespace Stripe.Payments.Platform.U1234567.Merchants.Interfaces.Rest.Resources;

public record AccountResource(
    long Id,
    string BusinessName,
    TaxIdentityResource TaxIdentity,
    string AccountStatus,
    MoneyResource TotalProcessedPayment,
    DateTime? LastTransactionDate);

/// <summary>
/// Represents a tax identity in an API response.
/// </summary>
public record TaxIdentityResource(string TaxId, string CountryCode);

/// <summary>
/// Represents a monetary amount in an API response.
/// </summary>
public record MoneyResource(decimal Amount, string Currency);