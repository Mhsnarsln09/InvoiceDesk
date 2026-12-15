using InvoiceDesk.Application.Customers;
using InvoiceDesk.Domain.Entities;
using InvoiceDesk.Domain.Exceptions;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;

namespace InvoiceDesk.Infrastructure.Persistence.Repositories;

public sealed class CustomerRepository : ICustomerRepository
{
    private readonly AppDbContext _dbContext;

    public CustomerRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<Customer?> GetByIdAsync(int id)
    {
        return await _dbContext.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);
    }

    public async Task<IReadOnlyList<Customer>> GetAllAsync()
    {
        return await _dbContext.Customers
            .AsNoTracking()
            .OrderBy(c => c.Title)
            .ToListAsync();
    }

    public async Task<bool> ExistsByTaxNumberAsync(string taxNumber)
    {
        return await _dbContext.Customers
            .AnyAsync(c => c.TaxNumber == taxNumber);
    }

    public async Task AddAsync(Customer customer)
    {
        try
        {
            _dbContext.Customers.Add(customer);
            await _dbContext.SaveChangesAsync();
        }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException sqlEx && (sqlEx.Number == 2601 || sqlEx.Number == 2627))
        {
            throw new DomainException($"A customer with tax number '{customer.TaxNumber}' already exists.");
        }
    }
}
