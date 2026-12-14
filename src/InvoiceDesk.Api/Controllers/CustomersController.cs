using InvoiceDesk.Application.Customers;
using InvoiceDesk.Domain.Entities;
using InvoiceDesk.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoiceDesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CustomersController : ControllerBase
{
    private readonly AppDbContext _dbContext;

    public CustomersController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create(CreateCustomerRequest request)
    {
        var exists = await _dbContext.Customers
            .AnyAsync(c => c.TaxNumber == request.TaxNumber);

        if (exists)
        {
            return Problem(
                title: "Customer already exists",
                detail: $"A customer with tax number '{request.TaxNumber}' already exists.",
                statusCode: StatusCodes.Status409Conflict);
        }

        var customer = new Customer(
            request.Title,
            request.TaxNumber,
            request.Email);

        _dbContext.Customers.Add(customer);
        await _dbContext.SaveChangesAsync();

        var customerDto = new CustomerDto(customer.Id, customer.Title, customer.TaxNumber, customer.Email);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customerDto);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetAll()
    {
        var customers = await _dbContext.Customers
            .OrderBy(c => c.Title)
            .Select(c => new CustomerDto(c.Id, c.Title, c.TaxNumber, c.Email))
            .ToListAsync();

        return Ok(customers);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerDto>> GetById(int id)
    {
        var customer = await _dbContext.Customers
            .Where(c => c.Id == id)
            .Select(c => new CustomerDto(c.Id, c.Title, c.TaxNumber, c.Email))
            .FirstOrDefaultAsync();

        if (customer == null)
        {
            return NotFound();
        }

        return Ok(customer);
    }
}
