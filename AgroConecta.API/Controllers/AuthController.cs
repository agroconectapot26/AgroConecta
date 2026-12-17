using System.Security.Claims;
using AgroConecta.API.Models.Dtos;
using AgroConecta.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroConecta.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    private int ObtenerIdUsuario()
    {
        string? idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return int.TryParse(idClaim, out int id) ? id : 0;
    }

    [HttpPost("registro")]
    public async Task<IActionResult> Registrar([FromBody] RegistroRequestDto request)
    {
        var (ok, statusCode, mensaje, data) = await _authService.RegistrarAsync(request);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
    {
        var (ok, statusCode, mensaje, data) = await _authService.LoginAsync(request);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpPost("recuperar/solicitar")]
    public async Task<IActionResult> SolicitarRecuperacion([FromBody] SolicitarRecuperacionRequestDto request)
    {
        var (ok, statusCode, mensaje, data) = await _authService.SolicitarRecuperacionAsync(request);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpPost("recuperar/restablecer")]
    public async Task<IActionResult> RestablecerContrasena([FromBody] RestablecerContrasenaRequestDto request)
    {
        var (ok, statusCode, mensaje, data) = await _authService.RestablecerContrasenaAsync(request);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [Authorize]
    [HttpGet("perfil")]
    public async Task<IActionResult> ObtenerPerfil()
    {
        int idUsuario = ObtenerIdUsuario();
        if (idUsuario <= 0)
            return Unauthorized(new { ok = false, mensaje = "Sesión no válida.", data = (object?)null });

        var (ok, statusCode, mensaje, data) = await _authService.ObtenerPerfilAsync(idUsuario);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [Authorize]
    [HttpPut("perfil")]
    public async Task<IActionResult> ActualizarPerfil([FromBody] ActualizarPerfilRequestDto request)
    {
        int idUsuario = ObtenerIdUsuario();
        if (idUsuario <= 0)
            return Unauthorized(new { ok = false, mensaje = "Sesión no válida.", data = (object?)null });

        var (ok, statusCode, mensaje, data) = await _authService.ActualizarPerfilAsync(idUsuario, request);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [Authorize]
    [HttpPost("perfil/telefonos")]
    public async Task<IActionResult> AgregarTelefonoSecundario([FromBody] AgregarTelefonoSecundarioRequestDto request)
    {
        int idUsuario = ObtenerIdUsuario();
        if (idUsuario <= 0)
            return Unauthorized(new { ok = false, mensaje = "Sesión no válida.", data = (object?)null });

        var (ok, statusCode, mensaje, data) = await _authService.AgregarTelefonoSecundarioAsync(idUsuario, request);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [Authorize]
    [HttpDelete("perfil/telefonos/{idTelefono:int}")]
    public async Task<IActionResult> EliminarTelefonoSecundario(int idTelefono)
    {
        int idUsuario = ObtenerIdUsuario();
        if (idUsuario <= 0)
            return Unauthorized(new { ok = false, mensaje = "Sesión no válida.", data = (object?)null });

        var (ok, statusCode, mensaje, data) = await _authService.EliminarTelefonoSecundarioAsync(idUsuario, idTelefono);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [Authorize]
    [HttpPut("perfil/password")]
    public async Task<IActionResult> CambiarContrasena([FromBody] CambiarContrasenaPerfilRequestDto request)
    {
        int idUsuario = ObtenerIdUsuario();
        if (idUsuario <= 0)
            return Unauthorized(new { ok = false, mensaje = "Sesión no válida.", data = (object?)null });

        var (ok, statusCode, mensaje, data) = await _authService.CambiarContrasenaPerfilAsync(idUsuario, request);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }
}