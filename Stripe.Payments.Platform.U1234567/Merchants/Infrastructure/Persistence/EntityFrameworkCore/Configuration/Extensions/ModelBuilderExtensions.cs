using Microsoft.EntityFrameworkCore;
using Stripe.Payments.Platform.U1234567.Merchants.Domain.Model.Aggregates;

namespace Stripe.Payments.Platform.U1234567.Merchants.Infrastructure.Persistence.EntityFrameworkCore.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyMerchantsConfiguration(this ModelBuilder builder)
    {
        // Merchants context
        builder.Entity<Account>(account =>
        {
            // define id como clave generada por la base de datos
            account.HasKey(a => a.Id);
            account.Property(a => a.Id)
                .ValueGeneratedOnAdd();
            
            account.Property(a => a.BusinessName)
                .IsRequired()
                .HasMaxLength(200);

            // guarda el estado como texto: verfied o suspended
            account.Property(a => a.AccountStatus)
                .HasConversion<string>()
                .IsRequired();
            
            // Ownsone configura con datos que pertenecen a la cuenta

            account.OwnsOne(a => a.TaxIdentity, taxIdentity =>
            {
                taxIdentity.WithOwner().HasForeignKey("AccountId");
                taxIdentity.Property<long>("AccountId").HasColumnName("id");

                taxIdentity.Property(t => t.TaxId)
                    .IsRequired()
                    .HasMaxLength(50);

                taxIdentity.Property(t => t.CountryCode)
                    .IsRequired()
                    .HasMaxLength(2);
            });

            account.OwnsOne(a => a.TotalProcessedPayment, money =>
            {
                money.WithOwner().HasForeignKey("AccountId");
                money.Property<long>("AccountId").HasColumnName("id");
                money.Property(m => m.Amount)
                    .IsRequired()
                    .HasColumnType("decimal(18,2)"); // permite guardar imports con dos decimales
                
                money.Property(m => m.Currency)
                    .IsRequired()
                    .HasMaxLength(3);
            });
            
            account.Navigation(a => a.TaxIdentity).IsRequired();
            account.Navigation(a => a.TotalProcessedPayment).IsRequired();

            account.Ignore(a => a.DomainEvents);
        });
    }
}