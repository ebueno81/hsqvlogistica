using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Security.Cryptography;
using System.Text;

namespace HsqvLogistica.Controllers.Integraciones;

public sealed class MarketingApiKeyFilter : IAsyncAuthorizationFilter
{
    private readonly IConfiguration _configuration;

    public MarketingApiKeyFilter(
        IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public Task OnAuthorizationAsync(
        AuthorizationFilterContext context)
    {
        var configurada = _configuration[
            "Integraciones:Marketing:ApiKey"];

        var recibida = context.HttpContext.Request
            .Headers["X-HSQV-Marketing-Key"]
            .ToString();

        if (string.IsNullOrWhiteSpace(configurada) ||
            string.IsNullOrWhiteSpace(recibida))
        {
            context.Result = new UnauthorizedResult();
            return Task.CompletedTask;
        }

        var hashConfigurado = SHA256.HashData(
            Encoding.UTF8.GetBytes(configurada));

        var hashRecibido = SHA256.HashData(
            Encoding.UTF8.GetBytes(recibida));

        if (!CryptographicOperations.FixedTimeEquals(
                hashConfigurado,
                hashRecibido))
        {
            context.Result = new UnauthorizedResult();
        }

        return Task.CompletedTask;
    }
}
