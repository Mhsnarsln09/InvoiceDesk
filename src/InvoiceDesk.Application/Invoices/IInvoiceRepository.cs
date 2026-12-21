using InvoiceDesk.Domain.Entities;

namespace InvoiceDesk.Application.Invoices;

public interface IInvoiceRepository
{
    Task<Invoice?> GetByIdAsync(int id);
    Task<Invoice?> GetByIdForUpdateAsync(int id);
    Task SaveChangesAsync();
}
