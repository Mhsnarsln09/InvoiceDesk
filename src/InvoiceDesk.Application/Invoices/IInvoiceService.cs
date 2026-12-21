namespace InvoiceDesk.Application.Invoices;

public interface IInvoiceService
{
    Task<bool> ApproveAsync(int invoiceId);
    Task<string?> GetXmlAsync(int invoiceId);
}
