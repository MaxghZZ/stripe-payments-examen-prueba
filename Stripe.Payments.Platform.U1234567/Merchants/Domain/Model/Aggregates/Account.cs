using Stripe.Payments.Platform.U1234567.Merchants.Domain.Model.ValueObjects;
using Stripe.Payments.Platform.U1234567.Shared.Domain.Model.Aggregates.Internal;
using Stripe.Payments.Platform.U1234567.Shared.Domain.Model.ValueObjects;

namespace Stripe.Payments.Platform.U1234567.Merchants.Domain.Model.Aggregates;

public partial class Account : AggregateRoot
{
    public long Id { get; set; }
    public string BusinessName { get; private set; } = string.Empty;
    public TaxIdentity TaxIdentity { get; private set; } = null!;
    public EAccountStatus AccountStatus { get; private set; }
    public Money TotalProcessedPayment { get; private set; } = null!;
    public DateTime? LastTransactionDate { get; private set; }

    private Account ()
    {
        
    }
    public Account(
        string businessName,
        TaxIdentity taxIdentity,
        EAccountStatus accountStatus,
        Money totalProcessedPayment
        )
    {
        BusinessName = businessName;
        TaxIdentity = taxIdentity;
        AccountStatus = accountStatus;
        TotalProcessedPayment = totalProcessedPayment;
    }

    public bool IsProcessingAllowed()
    {
        return AccountStatus == EAccountStatus.Verified;
    }

    public void RegisterPayment(decimal amount, DateTime recordeAt)
    {
        TotalProcessedPayment = new Money(
            TotalProcessedPayment.Amount + amount,
            TotalProcessedPayment.Currency
        );
        
        LastTransactionDate = recordeAt;
    }

    
}