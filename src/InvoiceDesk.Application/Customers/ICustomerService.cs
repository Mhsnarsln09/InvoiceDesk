namespace InvoiceDesk.Application.Customers;

public interface ICustomerService
{
    Task<CustomerDto?> GetByIdAsync(int id);
    Task<IReadOnlyList<CustomerDto>> GetAllAsync();
    Task<CustomerDto> CreateAsync(CreateCustomerRequest request);
}
