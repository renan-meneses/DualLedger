using DualLedger.Domain.Interfaces;
using DualLedger.Domain.Services;
using DualLedger.Infrastructure.Data;
using DualLedger.Infrastructure.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace DualLedger.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddSingleton(new DbSession(connectionString));
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<IAccountRepository, AccountRepository>();
        services.AddScoped<ICreditCardRepository, CreditCardRepository>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<ITransactionRepository, TransactionRepository>();

        return services;
    }

    public static IServiceCollection AddDomainServices(this IServiceCollection services)
    {
        services.AddScoped<CreditCardEngine>();
        services.AddScoped<IntegrationBridgeService>();
        return services;
    }
}
