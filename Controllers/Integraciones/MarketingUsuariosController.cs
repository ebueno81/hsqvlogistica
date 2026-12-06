
using HsqvLogistica.Models.DTOs.Integraciones;
using HsqvLogistica.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace HsqvLogistica.Controllers.Integraciones;

[ApiController]
[Route("api/integraciones/marketing/usuarios")]
[ServiceFilter(typeof(MarketingApiKeyFilter))]
public class MarketingUsuariosController : ControllerBase
{
    private readonly IUsuarioIntegracionService _service;

    public MarketingUsuariosController(
        IUsuarioIntegracionService service)
    {
        _service = service;
    }

    // ==========================================
    // VERIFICAR USUARIO EN LOGÍSTICA
    // ==========================================

    [HttpGet("verificar")]
    public async Task<IActionResult> Verificar(
        [FromQuery] string usuario,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(usuario))
        {
            return BadRequest(new
            {
                Mensaje = "Debe indicar el usuario."
            });
        }

        var resultado = await _service.VerificarAsync(
            usuario.Trim(),
            cancellationToken);

        return Ok(resultado);
    }

    // ==========================================
    // CREAR O ACTUALIZAR DESDE MARKETING
    // ==========================================

    [HttpPut("{idUsuarioMarketing:int}")]
    public async Task<IActionResult> Sincronizar(
        int idUsuarioMarketing,
        [FromBody] MarketingUsuarioSyncDto dto,
        CancellationToken cancellationToken)
    {
        if (idUsuarioMarketing <= 0)
        {
            return BadRequest(new
            {
                Mensaje = "Identificador de Marketing inválido."
            });
        }

        var resultado = await _service.SincronizarAsync(
            idUsuarioMarketing,
            dto,
            cancellationToken);

        if (resultado.Estado == "CONFLICTO")
            return Conflict(resultado);

        if (!resultado.Correcto)
            return BadRequest(resultado);

        return Ok(resultado);
    }
}
