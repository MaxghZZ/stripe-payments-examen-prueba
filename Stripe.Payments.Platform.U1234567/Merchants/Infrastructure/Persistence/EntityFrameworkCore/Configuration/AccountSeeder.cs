using Microsoft.EntityFrameworkCore;
using Stripe.Payments.Platform.U1234567.Merchants.Domain.Model.Aggregates;
using Stripe.Payments.Platform.U1234567.Merchants.Domain.Model.ValueObjects;
using Stripe.Payments.Platform.U1234567.Shared.Domain.Model.ValueObjects;

namespace Stripe.Payments.Platform.U1234567.Merchants.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
//Las 5 cuentas que pide el enunciado
public static class AccountSeeder
{
    public static async Task SeedAsync(
        DbContext context,
        CancellationToken cancellationToken = default)
    {
        var accounts = new[]
        {
            new Account(
                "Retail Corp",
                new TaxIdentity("TX-991", "PE"),
                EAccountStatus.Verified,
                new Money(0m, "USD")) { Id = 1 },

            new Account(
                "Tech Services",
                new TaxIdentity("TX-882", "US"),
                EAccountStatus.Verified,
                new Money(0m, "USD")) { Id = 2 },

            new Account(
                "Global Goods",
                new TaxIdentity("TX-773", "ES"),
                EAccountStatus.Suspended,
                new Money(0m, "USD")) { Id = 3 },

            new Account(
                "Innovative Solutions",
                new TaxIdentity("TX-664", "MX"),
                EAccountStatus.Verified,
                new Money(0m, "USD")) { Id = 4 },

            new Account(
                "Creative Studio",
                new TaxIdentity("TX-555", "CL"),
                EAccountStatus.Verified,
                new Money(0m, "USD")) { Id = 5 }
        };

        foreach (var account in accounts)
        {
            var exists = await context.Set<Account>()
                .AnyAsync(a => a.Id == account.Id, cancellationToken);

            if (!exists)
                await context.Set<Account>().AddAsync(account, cancellationToken);
        }

        await context.SaveChangesAsync(cancellationToken);
    }
}