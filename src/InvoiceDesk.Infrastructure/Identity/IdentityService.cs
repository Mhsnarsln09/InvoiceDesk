using InvoiceDesk.Application.Auth;
using InvoiceDesk.Infrastructure.Authentication;
using Microsoft.AspNetCore.Identity;

namespace InvoiceDesk.Infrastructure.Identity;

public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtTokenGenerator _jwtTokenGenerator;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        JwtTokenGenerator jwtTokenGenerator)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<RegisterResult> RegisterAsync(RegisterRequest request)
    {
        var user = new ApplicationUser { UserName = request.Email, Email = request.Email };
        var result = await _userManager.CreateAsync(user, request.Password);

        if (result.Succeeded)
        {
            var roleResult = await _userManager.AddToRoleAsync(user, Roles.Accountant);

            if (!roleResult.Succeeded)
            {
                return new RegisterResult(
                    false,
                    null,
                    roleResult.Errors.Select(error => error.Description).ToList());
            }

            return new RegisterResult(true, user.Id, Array.Empty<string>());
        }

        return new RegisterResult(false, null, result.Errors.Select(e => e.Description).ToList());
    }

    public async Task<LoginResult?> LoginAsync(LoginRequest request)
    {
        var user = await _userManager.FindByEmailAsync(request.Email);

        if (user is null)
        {
            return null;
        }

        var passwordIsValid = await _userManager.CheckPasswordAsync(
            user,
            request.Password);

        if (!passwordIsValid)
        {
            return null;
        }

        return _jwtTokenGenerator.GenerateToken(user);
    }
}