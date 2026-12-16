using System.Text;
using InvoiceDesk.Api.ErrorHandling;
using InvoiceDesk.Application;
using InvoiceDesk.Infrastructure;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddOpenApi();

var issuer = builder.Configuration["Jwt:Issuer"];

if (string.IsNullOrWhiteSpace(issuer))
{
    throw new InvalidOperationException(
        "Jwt:Issuer is not configured. "
        + "Set it via user secrets or environment variables before starting the API.");
}

var audience = builder.Configuration["Jwt:Audience"];

if (string.IsNullOrWhiteSpace(audience))
{
    throw new InvalidOperationException(
        "Jwt:Audience is not configured. "
        + "Set it in appsettings.json variables before starting the API.");
}

var signingKey = builder.Configuration["Jwt:Key"];

if (string.IsNullOrWhiteSpace(signingKey)
    || Encoding.UTF8.GetByteCount(signingKey) < 32)
{
    throw new InvalidOperationException(
        "Jwt:Key is not configured or is shorter than 32 bytes. "
        + "Set it in appsettings.json variables before starting the API.");
}

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidIssuer = issuer,
            ValidAudience = audience,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)),
            RoleClaimType = "role"
        };
    });

var app = builder.Build();

app.UseExceptionHandler();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "InvoiceDesk API v1"));
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
