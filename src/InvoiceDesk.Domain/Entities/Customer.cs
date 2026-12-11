namespace InvoiceDesk.Domain.Entities
{
    public class Customer
    {
        public Customer(int id, string title, string taxNumber, string email)
        {
            if (string.IsNullOrWhiteSpace(title))
            {
                throw new ArgumentException("Title cannot be null or empty.", nameof(title));
            }
            if (string.IsNullOrWhiteSpace(taxNumber))
            {
                throw new ArgumentException("Tax number cannot be null or empty.", nameof(taxNumber));
            }
            if (taxNumber.Length != 10 && taxNumber.Length != 11)
            {
                throw new ArgumentException("Tax number must be either 10 or 11 digits.", nameof(taxNumber));
            }
            if (!taxNumber.All(char.IsAsciiDigit))
            {
                throw new ArgumentException("Tax number must contain only digits.", nameof(taxNumber));
            }
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
            {
                throw new ArgumentException("Email must be a valid email address.", nameof(email));
            }

            Id = id;
            Title = title;
            TaxNumber = taxNumber;  
            Email = email;
        }
        public int Id { get; private set; }
        public string Title { get; private set; }
        public string TaxNumber { get; private set; }
        public string Email { get; private set; }

    }
}