using InvoiceDesk.Application.Customers;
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