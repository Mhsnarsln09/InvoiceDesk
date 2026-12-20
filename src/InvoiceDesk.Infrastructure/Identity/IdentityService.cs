using InvoiceDesk.Application.Auth;
using InvoiceDesk.Infrastructure.Authentication;
using InvoiceDesk.Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;

namespace InvoiceDesk.Infrastructure.Identity;

public sealed class IdentityService : IIdentityService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly JwtTokenGenerator _jwtTokenGenerator;
    private readonly AppDbContext _dbContext;

    public IdentityService(
        UserManager<ApplicationUser> userManager,
        JwtTokenGenerator jwtTokenGenerator,
        AppDbContext dbContext)
    {
        _userManager = userManager;
        _jwtTokenGenerator = jwtTokenGenerator;
        _dbContext = dbContext;
    }

    public async Task<RegisterResult> RegisterAsync(RegisterRequest request)
    {
        await using var transaction = await _dbContext.Database.BeginTransactionAsync();

        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email
        };

        var createResult = await _userManager.CreateAsync(user, request.Password);

        if (!createResult.Succeeded)
        {
            return new RegisterResult(
                false,
                null,
                createResult.Errors.Select(error => error.Description).ToList());
        }

        var roleResult = await _userManager.AddToRoleAsync(user, Roles.Accountant);

        if (!roleResult.Succeeded)
        {
            return new RegisterResult(
                false,
                null,
                roleResult.Errors.Select(error => error.Description).ToList());
        }

        await transaction.CommitAsync();

        return new RegisterResult(true, user.Id, Array.Empty<string>());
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

        var roles = await _userManager.GetRolesAsync(user);

        return _jwtTokenGenerator.GenerateToken(user, roles);
    }
}
