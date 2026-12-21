using System.Text;
using InvoiceDesk.Application.Invoices;
using InvoiceDesk.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace InvoiceDesk.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class InvoicesController : ControllerBase
{
    private readonly AppDbContext _dbContext;
    private readonly IInvoiceXmlBuilder _invoiceXmlBuilder;

    public InvoicesController(AppDbContext dbContext, IInvoiceXmlBuilder invoiceXmlBuilder)
    {
        _dbContext = dbContext;
        _invoiceXmlBuilder = invoiceXmlBuilder;
    }

    [HttpGet("{invoiceId:int}/xml")]
    public async Task<IActionResult> GetInvoiceXml(int invoiceId)
    {
        var invoice = await _dbContext.Invoices.AsNoTracking().Include(i => i.Lines)
            .SingleOrDefaultAsync(i => i.Id == invoiceId);

        if (invoice is null)
        {
            return NotFound();
        }

        var customer = await _dbContext.Customers.AsNoTracking()
            .SingleAsync(c => c.Id == invoice.CustomerId);

        var xml = _invoiceXmlBuilder.Build(invoice, customer);
        return Content(xml, "application/xml", Encoding.UTF8);
    }

    [HttpPost("{invoiceId:int}/approve")]
    public async Task<IActionResult> ApproveInvoice(int invoiceId)
    {
        var invoice = await _dbContext.Invoices.Include(i => i.Lines)
            .SingleOrDefaultAsync(i => i.Id == invoiceId);

        if (invoice is null)
        {
            return NotFound();
        }

        invoice.Approve();
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }
}
