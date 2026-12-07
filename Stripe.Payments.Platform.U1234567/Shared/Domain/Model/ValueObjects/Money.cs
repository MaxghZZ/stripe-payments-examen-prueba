namespace Stripe.Payments.Platform.U1234567.Shared.Domain.Model.ValueObjects;

public record Money(decimal Amount, string Currency);
// record: representa valor inmutable
// Amount: monto, por ejemplo 150.00
// currency: moneda, por ejemplo USD