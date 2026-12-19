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

    public InvoicesController(AppDbContext dbContext)
    {
        _dbContext = dbContext;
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
