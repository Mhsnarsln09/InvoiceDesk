using InvoiceDesk.Application.Auth;
using Microsoft.AspNetCore.Identity;

namespace InvoiceDesk.Infrastructure.Identity;

public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;

    public IdentityService(UserManager<ApplicationUser> userManager)
    {
        _userManager = userManager;
    }

    public async Task<RegisterResult> RegisterAsync(RegisterRequest request)
    {
        var user = new ApplicationUser { UserName = request.Email, Email = request.Email };
        var result = await _userManager.CreateAsync(user, request.Password);

        if (result.Succeeded)
        {
            return new RegisterResult(true, user.Id, Array.Empty<string>());
        }

        return new RegisterResult(false, null, result.Errors.Select(e => e.Description).ToList());
    }
}