using AgroConecta.API.Models.Dtos;
using AgroConecta.API.Repositories;

namespace AgroConecta.API.Services;

public class CatalogoService
{
    private readonly CatalogoRepository _catalogoRepository;

    public CatalogoService(CatalogoRepository catalogoRepository)
    {
        _catalogoRepository = catalogoRepository;
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> ListarCatalogoAsync(
        CatalogoFiltroQueryDto filtro)
    {
        var resultado = await _catalogoRepository.ConsultarCatalogoAsync(filtro);
        return (true, 200, "Catálogo consultado correctamente.", resultado);
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> ObtenerDetalleAsync(int idCosecha)
    {
        if (idCosecha <= 0)
            return (false, 400, "El identificador de cosecha no es válido.", null);

        var detalle = await _catalogoRepository.ObtenerDetalleAsync(idCosecha);
        if (detalle is null)
            return (false, 404, "La cosecha solicitada no existe o fue eliminada.", null);

        return (true, 200, "Detalle de cosecha obtenido correctamente.", detalle);
    }
}