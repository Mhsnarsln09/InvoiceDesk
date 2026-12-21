using InvoiceDesk.Domain.Entities;

namespace InvoiceDesk.Application.Invoices;

public interface IInvoiceXmlBuilder
{
    string Build(Invoice invoice, Customer customer);
}
