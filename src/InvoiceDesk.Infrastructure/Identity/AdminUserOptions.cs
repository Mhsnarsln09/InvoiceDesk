using System.ComponentModel.DataAnnotations;

namespace InvoiceDesk.Infrastructure.Identity;

public sealed class AdminUserOptions
{
    public const string SectionName = "AdminUser";

    [Required, EmailAddress, StringLength(320)]
    public string Email { get; init; } = string.Empty;

    [Required]
    public string Password { get; init; } = string.Empty;
}
