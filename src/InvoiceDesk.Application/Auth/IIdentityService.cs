namespace InvoiceDesk.Application.Auth;

public interface IIdentityService
{
    Task<RegisterResult> RegisterAsync(RegisterRequest request);
}