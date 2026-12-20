using InvoiceDesk.Application.Auth;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace InvoiceDesk.Infrastructure.Identity;

public sealed class IdentitySeeder
{
    private readonly RoleManager<IdentityRole> _roleManager;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly AdminUserOptions _adminUserOptions;

    public IdentitySeeder(
        RoleManager<IdentityRole> roleManager,
        UserManager<ApplicationUser> userManager,
        IOptions<AdminUserOptions> adminUserOptions)
    {
        _roleManager = roleManager;
        _userManager = userManager;
        _adminUserOptions = adminUserOptions.Value;
    }

    public async Task SeedAsync()
    {
        string[] roles = [Roles.Admin, Roles.Accountant];

        foreach (var role in roles)
        {
            if (await _roleManager.RoleExistsAsync(role))
            {
                continue;
            }

            var result = await _roleManager.CreateAsync(new IdentityRole(role));

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    result.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"Failed to create role '{role}': {errors}");
            }
        }

        var adminUser = await _userManager.FindByEmailAsync(_adminUserOptions.Email);

        if (adminUser is null)
        {
            adminUser = new ApplicationUser
            {
                UserName = _adminUserOptions.Email,
                Email = _adminUserOptions.Email
            };

            var result = await _userManager.CreateAsync(adminUser, _adminUserOptions.Password);

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    result.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"Failed to create admin user '{_adminUserOptions.Email}': {errors}");
            }
        }

        if (!await _userManager.IsInRoleAsync(adminUser, Roles.Admin))
        {
            var result = await _userManager.AddToRoleAsync(adminUser, Roles.Admin);

            if (!result.Succeeded)
            {
                var errors = string.Join(
                    "; ",
                    result.Errors.Select(error => error.Description));

                throw new InvalidOperationException(
                    $"Failed to add admin user '{_adminUserOptions.Email}' to role '{Roles.Admin}': {errors}");
            }
        }
    }
}
