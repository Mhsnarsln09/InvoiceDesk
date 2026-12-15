using InvoiceDesk.Application.Customers;
using Microsoft.Extensions.DependencyInjection;

namespace InvoiceDesk.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();

        return services;
    }
}