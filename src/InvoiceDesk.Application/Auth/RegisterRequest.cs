using System.ComponentModel.DataAnnotations;

namespace InvoiceDesk.Application.Auth;

public record RegisterRequest(
    [Required, EmailAddress, StringLength(320)] string Email,
    [Required, StringLength(100)] string Password);