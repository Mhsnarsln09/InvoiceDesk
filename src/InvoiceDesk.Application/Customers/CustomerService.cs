using InvoiceDesk.Domain.Entities;
using InvoiceDesk.Domain.Exceptions;

namespace InvoiceDesk.Application.Customers;

public sealed class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;

    public CustomerService(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    public async Task<CustomerDto?> GetByIdAsync(int id)
    {
        var customer = await _customerRepository.GetByIdAsync(id);

        if (customer == null)
        {
            return null;
        }

        return new CustomerDto(customer.Id, customer.Title, customer.TaxNumber, customer.Email);
    }

    public async Task<IReadOnlyList<CustomerDto>> GetAllAsync()
    {
        var customers = await _customerRepository.GetAllAsync();
        return customers.Select(c => new CustomerDto(c.Id, c.Title, c.TaxNumber, c.Email)).ToList();
    }

    public async Task<CustomerDto> CreateAsync(CreateCustomerRequest request)
    {
        var exists = await _customerRepository.ExistsByTaxNumberAsync(request.TaxNumber);

        if (exists)
        {
            throw new DomainException($"A customer with tax number '{request.TaxNumber}' already exists.");
        }

        var customer = new Customer(request.Title, request.TaxNumber, request.Email);
        await _customerRepository.AddAsync(customer);
        return new CustomerDto(customer.Id, customer.Title, customer.TaxNumber, customer.Email);
    }
}