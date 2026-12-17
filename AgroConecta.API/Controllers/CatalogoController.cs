using AgroConecta.API.Models.Dtos;
using AgroConecta.API.Services;
using Microsoft.AspNetCore.Mvc;

namespace AgroConecta.API.Controllers;

[ApiController]
[Route("api/catalogo")]
public class CatalogoController : ControllerBase
{
    private readonly CatalogoService _catalogoService;

    public CatalogoController(CatalogoService catalogoService)
    {
        _catalogoService = catalogoService;
    }

    [HttpGet]
    public async Task<IActionResult> Listar([FromQuery] CatalogoFiltroQueryDto filtro)
    {
        var (ok, statusCode, mensaje, data) = await _catalogoService.ListarCatalogoAsync(filtro);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Detalle(int id)
    {
        var (ok, statusCode, mensaje, data) = await _catalogoService.ObtenerDetalleAsync(id);
        return StatusCode(statusCode, new { ok, mensaje, data });
    }
}