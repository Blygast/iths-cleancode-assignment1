using CrmApp.Data;
using CrmApp.Pricing;
using Microsoft.Extensions.DependencyInjection;

namespace CrmApp;

public static class ServiceRegistration
{
    public static IServiceCollection AddCrmServices(this IServiceCollection services)
    {
        services.AddSingleton<ICustomerRepository>(_ => new InMemoryCustomerRepository());
        services.AddSingleton<INoteRepository>(_ => new InMemoryNoteRepository());
        services.AddSingleton<ICustomerService, CustomerService>();
        services.AddSingleton<INoteService, NoteService>();
        services.AddSingleton<ICustomerReport, CustomerReport>();
        services.AddSingleton<ICustomerValidator, CustomerValidator>();
        services.AddSingleton<IWelcomeMailSender, ConsoleWelcomeMailSender>();
        services.AddSingleton<IPriceRule, StandardPriceRule>();
        services.AddSingleton<IPriceRule, PremiumPriceRule>();
        services.AddSingleton<IPriceRule, VipPriceRule>();
        services.AddSingleton<IPriceRule, StudentPriceRule>();
        services.AddSingleton<IPriceCalculator, PriceCalculator>();

        return services;
    }
}
