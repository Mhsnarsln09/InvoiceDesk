namespace InvoiceDesk.Application.Auth;

public interface IIdentityService
{
    Task<RegisterResult> RegisterAsync(RegisterRequest request);
    Task<LoginResult?> LoginAsync(LoginRequest request);
}