using CoreWCF;

namespace InvoiceDesk.FakeGib.Contracts;

[ServiceContract(Namespace = ContractNamespace)]
public interface IInvoiceService
{
    public const string ContractNamespace = "http://fakegib.invoicedesk.test/";

    [OperationContract]
    SendInvoiceResult SendInvoice(string invoiceNumber, string invoiceXml);
}
