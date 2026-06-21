using DualLedger.Application.UseCases.Accounts;
using DualLedger.Application.UseCases.Auth;
using DualLedger.Application.UseCases.CreditCards;
using DualLedger.Application.UseCases.Invoices;
using DualLedger.Application.UseCases.Profile;
using DualLedger.Application.UseCases.Transactions;
using Microsoft.Extensions.DependencyInjection;

namespace DualLedger.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<AccountService>();
        services.AddScoped<AuthService>();
        services.AddScoped<CreditCardService>();
        services.AddScoped<TransactionService>();
        services.AddScoped<ProfileService>();
        services.AddScoped<InvoiceService>();
        return services;
    }
}
