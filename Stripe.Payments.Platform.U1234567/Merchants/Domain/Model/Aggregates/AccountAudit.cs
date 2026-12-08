using Stripe.Payments.Platform.U1234567.Shared.Domain.Model.Entities;

namespace Stripe.Payments.Platform.U1234567.Merchants.Domain.Model.Aggregates;

public partial class Account : IAuditableEntity
{
    public DateTimeOffset? CreatedAt { get; set; }
    public DateTimeOffset? UpdatedAt { get; set; }
}