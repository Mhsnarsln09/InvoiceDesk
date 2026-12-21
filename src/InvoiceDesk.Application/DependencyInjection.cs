using InvoiceDesk.Application.Customers;
using InvoiceDesk.Application.Invoices;
using Microsoft.Extensions.DependencyInjection;

namespace InvoiceDesk.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<ICustomerService, CustomerService>();
        services.AddScoped<IInvoiceService, InvoiceService>();

        return services;
    }
}
