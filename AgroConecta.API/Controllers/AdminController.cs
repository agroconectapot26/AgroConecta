using AgroConecta.API.Models.Dtos;
using AgroConecta.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AgroConecta.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Administrador")]
public class AdminController : ControllerBase
{
    private readonly AdminService _adminService;

    public AdminController(AdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("veredas")]
    public async Task<IActionResult> ListarVeredasAdmin([FromQuery] bool soloActivas = false)
    {
        var (ok, statusCode, mensaje, data) = await _adminService.ListarVeredasAsync(soloActivas);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpPost("veredas")]
    public async Task<IActionResult> CrearVereda([FromBody] GuardarCatalogoRequestDto request)
    {
        request.Id = null;
        var (ok, statusCode, mensaje, data) = await _adminService.GuardarVeredaAsync(request);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpPut("veredas/{id:int}")]
    public async Task<IActionResult> EditarVereda(int id, [FromBody] GuardarCatalogoRequestDto request)
    {
        request.Id = id;
        var (ok, statusCode, mensaje, data) = await _adminService.GuardarVeredaAsync(request);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpPatch("veredas/{id:int}/estado")]
    public async Task<IActionResult> EstadoVereda(int id, [FromBody] CambiarEstadoCatalogoRequestDto request)
    {
        var (ok, statusCode, mensaje, data) = await _adminService.CambiarEstadoVeredaAsync(id, request.Activo);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpGet("productos")]
    public async Task<IActionResult> ListarProductosAdmin([FromQuery] bool soloActivos = false)
    {
        var (ok, statusCode, mensaje, data) = await _adminService.ListarProductosAsync(soloActivos);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpPost("productos")]
    public async Task<IActionResult> CrearProducto([FromBody] GuardarCatalogoRequestDto request)
    {
        request.Id = null;
        var (ok, statusCode, mensaje, data) = await _adminService.GuardarProductoAsync(request);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpPut("productos/{id:int}")]
    public async Task<IActionResult> EditarProducto(int id, [FromBody] GuardarCatalogoRequestDto request)
    {
        request.Id = id;
        var (ok, statusCode, mensaje, data) = await _adminService.GuardarProductoAsync(request);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpPatch("productos/{id:int}/estado")]
    public async Task<IActionResult> EstadoProducto(int id, [FromBody] CambiarEstadoCatalogoRequestDto request)
    {
        var (ok, statusCode, mensaje, data) = await _adminService.CambiarEstadoProductoAsync(id, request.Activo);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpGet("cosechas")]
    public async Task<IActionResult> ListarCosechas([FromQuery] string? estado = null)
    {
        var (ok, statusCode, mensaje, data) = await _adminService.ListarCosechasAdminAsync(estado);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpPatch("cosechas/{id:int}/moderar")]
    public async Task<IActionResult> ModerarCosecha(int id, [FromBody] ModerarCosechaRequestDto request)
    {
        var (ok, statusCode, mensaje, data) = await _adminService.ModerarCosechaAsync(id, request);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }
}