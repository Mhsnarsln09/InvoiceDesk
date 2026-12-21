using System.Globalization;
using System.Xml.Linq;
using InvoiceDesk.Application.Invoices;
using InvoiceDesk.Domain.Entities;

namespace InvoiceDesk.Infrastructure.Xml;

public sealed class UblInvoiceXmlBuilder : IInvoiceXmlBuilder
{
    private static readonly XNamespace InvoiceNamespace = "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2";
    private static readonly XNamespace Cbc = "urn:oasis:names:specification:ubl:schema:xsd:CommonBasicComponents-2";
    private static readonly XNamespace Cac = "urn:oasis:names:specification:ubl:schema:xsd:CommonAggregateComponents-2";

    private const string CurrencyCode = "TRY";
    private const string UnitCode = "C62";
    private const string TaxNumberSchemeId = "VKN";
    private const string NationalIdentitySchemeId = "TCKN";

    public string Build(Invoice invoice, Customer customer)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(customer);

        var root = new XElement(InvoiceNamespace + "Invoice",
            new XAttribute(XNamespace.Xmlns + "cbc", Cbc),
            new XAttribute(XNamespace.Xmlns + "cac", Cac),
            new XElement(Cbc + "ID", invoice.InvoiceNumber),
            new XElement(Cbc + "IssueDate", invoice.IssueDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            new XElement(Cbc + "DocumentCurrencyCode", CurrencyCode),
            new XElement(Cac + "AccountingCustomerParty",
                new XElement(Cac + "Party",
                    new XElement(Cac + "PartyIdentification",
                        new XElement(Cbc + "ID",
                            new XAttribute("schemeID", customer.TaxNumber.Length == 10 ? TaxNumberSchemeId : NationalIdentitySchemeId),
                            customer.TaxNumber)),
                    new XElement(Cac + "PartyName",
                        new XElement(Cbc + "Name", customer.Title)))),
            new XElement(Cac + "TaxTotal",
                CreateAmount("TaxAmount", invoice.VatTotal)),
            new XElement(Cac + "LegalMonetaryTotal",
                CreateAmount("LineExtensionAmount", invoice.Subtotal),
                CreateAmount("TaxInclusiveAmount", invoice.GrandTotal),
                CreateAmount("PayableAmount", invoice.GrandTotal)),
            invoice.Lines.OrderBy(line => line.Id)
                .Select((line, index) => CreateInvoiceLine(line, index + 1)));

        var declaration = new XDeclaration("1.0", "utf-8", null);
        return declaration + Environment.NewLine + root.ToString();
    }

    private static XElement CreateAmount(string name, decimal amount)
    {
        return new XElement(Cbc + name,
            new XAttribute("currencyID", CurrencyCode),
            amount.ToString("F2", CultureInfo.InvariantCulture));
    }

    private static XElement CreateInvoiceLine(InvoiceLine line, int lineNumber)
    {
        return new XElement(Cac + "InvoiceLine",
            new XElement(Cbc + "ID", lineNumber),
            new XElement(Cbc + "InvoicedQuantity",
                new XAttribute("unitCode", UnitCode),
                line.Quantity),
            CreateAmount("LineExtensionAmount", line.LineTotal),
            new XElement(Cac + "TaxTotal",
                CreateAmount("TaxAmount", line.VatAmount)),
            new XElement(Cac + "Item",
                new XElement(Cbc + "Name", line.Description)),
            new XElement(Cac + "Price",
                CreateAmount("PriceAmount", line.UnitPrice)));
    }
}
