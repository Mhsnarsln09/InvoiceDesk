using InvoiceDesk.Application.Auth;
using Microsoft.AspNetCore.Mvc;

namespace InvoiceDesk.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class AuthController : ControllerBase
{
    private readonly IIdentityService _identityService;

    public AuthController(IIdentityService identityService)
    {
        _identityService = identityService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var result = await _identityService.RegisterAsync(request);

        if (!result.Succeeded)
        {
            return BadRequest(result.Errors);
        }

        var body = new
        {
            Id = result.UserId,
            email = request.Email
        };

        return StatusCode(StatusCodes.Status201Created, body);
    }
}