using System.ComponentModel.DataAnnotations;

namespace InvoiceDesk.Application.Customers;

public record CreateCustomerRequest(
    [Required, StringLength(200, MinimumLength = 2)] string Title,
    [Required, RegularExpression("^[0-9]{10,11}$", ErrorMessage = "Tax number must be 10 or 11 digits.")] string TaxNumber,
    [Required, EmailAddress, StringLength(320)] string Email);
