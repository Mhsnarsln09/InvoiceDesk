namespace InvoiceDesk.Domain.Entities
{
    public class InvoiceLine
    {
        public InvoiceLine(string description, int quantity, decimal unitPrice, decimal vatRate)
        {
            if (quantity <= 0)
            {
                throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
            }
            if (unitPrice <= 0)
            {
                throw new ArgumentException("Unit price must be greater than zero.", nameof(unitPrice));
            }
            if (vatRate < 0m || vatRate > 1m)
            {
                throw new ArgumentOutOfRangeException(nameof(vatRate), "VAT rate must be between 0 and 1.");
            }
            Description = description;
            Quantity = quantity;
            UnitPrice = unitPrice;
            VatRate = vatRate;
        }

        public int Id { get; private set; }

        public string Description { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }
        public decimal VatRate { get; private set; }
        public decimal LineTotal => Quantity * UnitPrice;
        public decimal VatAmount => Math.Round(LineTotal * VatRate, 2, MidpointRounding.AwayFromZero);

    }
}