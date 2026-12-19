using InvoiceDesk.Domain.Enums;
using InvoiceDesk.Domain.Exceptions;

namespace InvoiceDesk.Domain.Entities
{
    public class Invoice
    {
        public Invoice(string invoiceNumber, int customerId, DateTime issueDate)
        {
            if (string.IsNullOrWhiteSpace(invoiceNumber))
            {
                throw new ArgumentException("Invoice number cannot be null or empty.", nameof(invoiceNumber));
            }
            if (customerId <= 0)
            {
                throw new ArgumentException("Customer ID must be greater than zero.", nameof(customerId));
            }

            InvoiceNumber = invoiceNumber;
            CustomerId = customerId;
            IssueDate = issueDate;
            Status = InvoiceStatus.Draft;
        }

        public int Id { get; private set; }
        public string InvoiceNumber { get; private set; }
        public int CustomerId { get; private set; }
        public DateTime IssueDate { get; private set; }
        public InvoiceStatus Status { get; private set; }

        private readonly List<InvoiceLine> _lines = new();

        public IReadOnlyCollection<InvoiceLine> Lines => _lines.AsReadOnly();

        public decimal Subtotal => _lines.Sum(line => line.LineTotal);
        public decimal VatTotal => _lines.Sum(line => line.VatAmount);
        public decimal GrandTotal => Subtotal + VatTotal;

        public void AddLine(InvoiceLine line)
        {
            if (line is null)
            {
                throw new ArgumentNullException(nameof(line), "Invoice line cannot be null.");
            }
            if (Status != InvoiceStatus.Draft)
            {
                throw new DomainException($"Lines can only be added to draft invoices. Current status: {Status}.");
            }
            _lines.Add(line);
        }
        
        public void Approve()
        {
            if (Status != InvoiceStatus.Draft)
            {
                throw new DomainException("Only draft invoices can be approved.");
            }
            if (!_lines.Any())
            {
                throw new DomainException("Cannot approve an invoice with no lines.");
            }
            Status = InvoiceStatus.Approved;
        }

        public void MarkAsSent()
        {
            if (Status != InvoiceStatus.Approved)
            {
                throw new DomainException("Only approved invoices can be marked as sent.");
            }
            Status = InvoiceStatus.Sent;
        }
            
    }
}