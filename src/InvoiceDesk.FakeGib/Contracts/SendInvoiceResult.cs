using System.Runtime.Serialization;

namespace InvoiceDesk.FakeGib.Contracts;

[DataContract(Namespace = IInvoiceService.ContractNamespace)]
public sealed class SendInvoiceResult
{
    [DataMember(Order = 1)]
    public Guid EnvelopeId { get; set; }

    [DataMember(Order = 2)]
    public string Status { get; set; } = string.Empty;
}
