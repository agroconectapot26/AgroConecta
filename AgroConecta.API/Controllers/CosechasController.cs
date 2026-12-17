using System.Security.Claims;
using AgroConecta.API.Models.Dtos;
using AgroConecta.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroConecta.API.Controllers;

[ApiController]
[Route("api/cosechas")]
[Authorize]
public class CosechasController : ControllerBase
{
    private readonly CosechasService _cosechasService;

    public CosechasController(CosechasService cosechasService)
    {
        _cosechasService = cosechasService;
    }

    private int ObtenerIdUsuario()
    {
        string? idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idClaim, out int id) ? id : 0;
    }

    [HttpPost]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Crear([FromForm] CrearCosechaRequestDto request)
    {
        int idUsuario = ObtenerIdUsuario();
        if (idUsuario <= 0)
            return Unauthorized(new { ok = false, mensaje = "Sesión no válida.", data = (object?)null });

        var (ok, statusCode, mensaje, data) = await _cosechasService.CrearAsync(idUsuario, request);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpGet("mis-cosechas")]
    public async Task<IActionResult> MisCosechas()
    {
        int idUsuario = ObtenerIdUsuario();
        if (idUsuario <= 0)
            return Unauthorized(new { ok = false, mensaje = "Sesión no válida.", data = (object?)null });

        var (ok, statusCode, mensaje, data) = await _cosechasService.ListarMiasAsync(idUsuario);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }


    [HttpPut("{id:int}")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Editar(int id, [FromForm] EditarCosechaRequestDto request)
    {
        int idUsuario = ObtenerIdUsuario();
        if (idUsuario <= 0)
            return Unauthorized(new { ok = false, mensaje = "Sesión no válida.", data = (object?)null });

        var (ok, statusCode, mensaje, data) = await _cosechasService.EditarAsync(id, idUsuario, request);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpPatch("{id:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int id, [FromBody] CambiarEstadoCosechaRequestDto request)
    {
        int idUsuario = ObtenerIdUsuario();
        if (idUsuario <= 0)
            return Unauthorized(new { ok = false, mensaje = "Sesión no válida.", data = (object?)null });

        var (ok, statusCode, mensaje, data) = await _cosechasService.CambiarEstadoAsync(id, idUsuario, request);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Eliminar(int id)
    {
        int idUsuario = ObtenerIdUsuario();
        if (idUsuario <= 0)
            return Unauthorized(new { ok = false, mensaje = "Sesión no válida.", data = (object?)null });

        var (ok, statusCode, mensaje, data) = await _cosechasService.EliminarAsync(id, idUsuario);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }
}