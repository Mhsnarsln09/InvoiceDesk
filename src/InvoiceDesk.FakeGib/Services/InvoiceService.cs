using System.Xml;
using System.Xml.Linq;
using CoreWCF;
using InvoiceDesk.FakeGib.Contracts;

namespace InvoiceDesk.FakeGib.Services;

[ServiceBehavior(Namespace = IInvoiceService.ContractNamespace)]
public sealed class InvoiceService : IInvoiceService
{
    private static readonly XName InvoiceRoot = XName.Get(
        "Invoice", "urn:oasis:names:specification:ubl:schema:xsd:Invoice-2");

    public SendInvoiceResult SendInvoice(string invoiceNumber, string invoiceXml)
    {
        if (string.IsNullOrWhiteSpace(invoiceXml))
        {
            throw InvalidInvoice("Invoice XML cannot be empty.");
        }

        XDocument document;
        try
        {
            using var input = new StringReader(invoiceXml);
            using var reader = XmlReader.Create(input, new XmlReaderSettings
            {
                DtdProcessing = DtdProcessing.Prohibit,
                XmlResolver = null
            });
            document = XDocument.Load(reader);
        }
        catch (XmlException)
        {
            throw InvalidInvoice("Invoice XML is not a valid XML document.");
        }

        if (document.Root?.Name != InvoiceRoot)
        {
            throw InvalidInvoice("The root element must be Invoice in the UBL Invoice namespace.");
        }

        return new SendInvoiceResult
        {
            EnvelopeId = Guid.NewGuid(),
            Status = "Accepted"
        };
    }

    private static FaultException InvalidInvoice(string message)
    {
        return new FaultException(message,
            FaultCode.CreateSenderFaultCode("InvalidInvoice", IInvoiceService.ContractNamespace));
    }
}
