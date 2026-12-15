using InvoiceDesk.Domain.Entities;

namespace InvoiceDesk.Application.Customers;

public interface ICustomerRepository
{
    Task<Customer?> GetByIdAsync(int id);

    Task<IReadOnlyList<Customer>> GetAllAsync();

    Task<bool> ExistsByTaxNumberAsync(string taxNumber);

    Task AddAsync(Customer customer);
}
