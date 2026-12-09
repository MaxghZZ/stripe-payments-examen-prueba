using Scalar.AspNetCore;
using Microsoft.EntityFrameworkCore;
using Stripe.Payments.Platform.U1234567.Merchants.Application.Internal.QueryServices;
using Stripe.Payments.Platform.U1234567.Merchants.Application.QueryServices;
using Stripe.Payments.Platform.U1234567.Merchants.Domain.Repositories;
using Stripe.Payments.Platform.U1234567.Merchants.Infrastructure.Persistence.EntityFrameworkCore.Configuration;
using Stripe.Payments.Platform.U1234567.Merchants.Infrastructure.Persistence.EntityFrameworkCore.Repositories;
using Stripe.Payments.Platform.U1234567.Shared.Infrastructure.Persistence.EntityFrameworkCore.Configuration;

var builder = WebApplication.CreateBuilder(args);







// Configure MySQL and asynchronous data seeding.
builder.Services.AddDbContext<AppDbContext>(options =>
{
    var connectionString =
        builder.Configuration.GetConnectionString("DefaultConnection");

    options.UseMySQL(connectionString!)
        .UseAsyncSeeding(async (context, _, cancellationToken) =>
        {
            await AccountSeeder.SeedAsync(context, cancellationToken);
        });
});

// Register Merchants services.
builder.Services.AddScoped<IAccountRepository, AccountRepository>();
builder.Services.AddScoped<IAccountQueryService, AccountQueryService>();






// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();





// Apply migrations and run asynchronous seeding.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await context.Database.MigrateAsync();
}








// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();