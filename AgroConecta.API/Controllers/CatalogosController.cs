using AgroConecta.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace AgroConecta.API.Controllers;

[ApiController]
[Route("api/catalogos")]
public class CatalogosController : ControllerBase
{
    private readonly AdminService _adminService;

    public CatalogosController(AdminService adminService)
    {
        _adminService = adminService;
    }

    [HttpGet("veredas")]
    public async Task<IActionResult> Veredas([FromQuery] bool soloActivas = true)
    {
        var (ok, statusCode, mensaje, data) = await _adminService.ListarVeredasAsync(soloActivas);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpGet("productos")]
    public async Task<IActionResult> Productos([FromQuery] bool soloActivos = true)
    {
        var (ok, statusCode, mensaje, data) = await _adminService.ListarProductosAsync(soloActivos);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }
}