using InvoiceDesk.Application.Customers;

namespace InvoiceDesk.Application.Invoices;

public sealed class InvoiceService : IInvoiceService
{
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IInvoiceXmlBuilder _invoiceXmlBuilder;

    public InvoiceService(
        IInvoiceRepository invoiceRepository,
        ICustomerRepository customerRepository,
        IInvoiceXmlBuilder invoiceXmlBuilder)
    {
        _invoiceRepository = invoiceRepository;
        _customerRepository = customerRepository;
        _invoiceXmlBuilder = invoiceXmlBuilder;
    }

    public async Task<bool> ApproveAsync(int invoiceId)
    {
        var invoice = await _invoiceRepository.GetByIdForUpdateAsync(invoiceId);
        if (invoice is null)
        {
            return false;
        }

        invoice.Approve();
        await _invoiceRepository.SaveChangesAsync();
        return true;
    }

    public async Task<string?> GetXmlAsync(int invoiceId)
    {
        var invoice = await _invoiceRepository.GetByIdAsync(invoiceId);
        if (invoice is null)
        {
            return null;
        }

        var customer = await _customerRepository.GetByIdAsync(invoice.CustomerId)
            ?? throw new InvalidOperationException($"Customer '{invoice.CustomerId}' for invoice '{invoiceId}' was not found.");

        return _invoiceXmlBuilder.Build(invoice, customer);
    }
}
