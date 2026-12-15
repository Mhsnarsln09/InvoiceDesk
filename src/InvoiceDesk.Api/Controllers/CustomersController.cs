using InvoiceDesk.Application.Customers;
using InvoiceDesk.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceDesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class CustomersController : ControllerBase
{
    private readonly ICustomerRepository _customerRepository;

    public CustomersController(ICustomerRepository customerRepository)
    {
        _customerRepository = customerRepository;
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> Create(CreateCustomerRequest request)
    {
        var exists = await _customerRepository.ExistsByTaxNumberAsync(request.TaxNumber);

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

        await _customerRepository.AddAsync(customer);

        var customerDto = new CustomerDto(customer.Id, customer.Title, customer.TaxNumber, customer.Email);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, customerDto);
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetAll()
    {
        var customers = await _customerRepository.GetAllAsync();
        var customerDtos = customers
            .Select(c => new CustomerDto(c.Id, c.Title, c.TaxNumber, c.Email))
            .ToList();
        return Ok(customerDtos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerDto>> GetById(int id)
    {
        var customer = await _customerRepository.GetByIdAsync(id);

        if (customer == null)
        {
            return NotFound();
        }
        var customerDto = new CustomerDto(customer.Id, customer.Title, customer.TaxNumber, customer.Email);
        return Ok(customerDto);
    }
}
