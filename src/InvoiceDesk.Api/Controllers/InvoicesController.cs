using System.Text;
using InvoiceDesk.Application.Invoices;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceDesk.Api.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public sealed class InvoicesController : ControllerBase
{
    private readonly IInvoiceService _invoiceService;

    public InvoicesController(IInvoiceService invoiceService)
    {
        _invoiceService = invoiceService;
    }

    [HttpGet("{invoiceId:int}/xml")]
    public async Task<IActionResult> GetInvoiceXml(int invoiceId)
    {
        var xml = await _invoiceService.GetXmlAsync(invoiceId);

        if (xml is null)
        {
            return NotFound();
        }

        return Content(xml, "application/xml", Encoding.UTF8);
    }

    [HttpPost("{invoiceId:int}/approve")]
    public async Task<IActionResult> ApproveInvoice(int invoiceId)
    {
        var approved = await _invoiceService.ApproveAsync(invoiceId);

        if (!approved)
        {
            return NotFound();
        }

        return NoContent();
    }
}
