namespace InvoiceDesk.Application.Auth;

public record RegisterResult(bool Succeeded, string? UserId, IReadOnlyList<string> Errors);