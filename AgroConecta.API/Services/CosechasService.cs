using AgroConecta.API.Models.Dtos;
using AgroConecta.API.Repositories;
using Microsoft.Data.SqlClient;

namespace AgroConecta.API.Services;

public class CosechasService
{
    private readonly CosechasRepository _cosechasRepository;
    private readonly IWebHostEnvironment _env;
    private static readonly string[] ExtensionesPermitidas = [".jpg", ".jpeg", ".png", ".webp"];
    private const long MaxTamanoBytes = 5 * 1024 * 1024; // 5 MB

    public CosechasService(CosechasRepository cosechasRepository, IWebHostEnvironment env)
    {
        _cosechasRepository = cosechasRepository;
        _env = env;
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> CrearAsync(
        int idUsuario,
        CrearCosechaRequestDto dto)
    {
        if (dto.IdProducto is null && string.IsNullOrWhiteSpace(dto.ProductoPersonalizado))
        {
            return (false, 400, "Debe seleccionar un producto o escribir el nombre del cultivo.", null);
        }

        if (dto.IdVereda is null && string.IsNullOrWhiteSpace(dto.UbicacionPersonalizada))
        {
            return (false, 400, "Debe seleccionar una vereda o escribir una ubicación.", null);
        }

        string? urlFoto = null;

        if (dto.Foto is not null && dto.Foto.Length > 0)
        {
            if (dto.Foto.Length > MaxTamanoBytes)
            {
                return (false, 400, "La fotografía no debe superar los 5 MB.", null);
            }

            string ext = Path.GetExtension(dto.Foto.FileName).ToLowerInvariant();
            if (!ExtensionesPermitidas.Contains(ext))
            {
                return (false, 400, "Formato de imagen no permitido. Use JPG, PNG o WEBP.", null);
            }

            string webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            string carpetaUploads = Path.Combine(webRoot, "uploads", "cosechas");
            Directory.CreateDirectory(carpetaUploads);

            string nombreArchivo = $"{Guid.NewGuid():N}{ext}";
            string rutaFisica = Path.Combine(carpetaUploads, nombreArchivo);

            await using var stream = new FileStream(rutaFisica, FileMode.Create);
            await dto.Foto.CopyToAsync(stream);

            urlFoto = $"/uploads/cosechas/{nombreArchivo}";
        }

        try
        {
            int idCosecha = await _cosechasRepository.PublicarCosechaAsync(
                idUsuario,
                dto.IdProducto,
                dto.ProductoPersonalizado,
                dto.IdVereda,
                dto.UbicacionPersonalizada,
                dto.Cantidad,
                dto.FechaDisponible,
                dto.Descripcion,
                urlFoto
            );

            return (true, 201, "Cosecha publicada correctamente.", new { idCosecha, urlFoto });
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            return (false, 400, ex.Message, null);
        }
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> ListarMiasAsync(int idUsuario)
    {
        var items = await _cosechasRepository.ListarPorProductorAsync(idUsuario);
        return (true, 200, "Cosechas obtenidas correctamente.", items);
    }


    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> EditarAsync(
        int idCosecha,
        int idUsuario,
        EditarCosechaRequestDto dto)
    {
        if (dto.IdProducto is null && string.IsNullOrWhiteSpace(dto.ProductoPersonalizado))
        {
            return (false, 400, "Debe seleccionar un producto o escribir el nombre del cultivo.", null);
        }

        if (dto.IdVereda is null && string.IsNullOrWhiteSpace(dto.UbicacionPersonalizada))
        {
            return (false, 400, "Debe seleccionar una vereda o escribir una ubicación.", null);
        }

        string? urlFotoNueva = null;
        string? fotoAnterior = null;

        if (dto.Foto is not null && dto.Foto.Length > 0)
        {
            if (dto.Foto.Length > MaxTamanoBytes)
            {
                return (false, 400, "La fotografía no debe superar los 5 MB.", null);
            }

            string ext = Path.GetExtension(dto.Foto.FileName).ToLowerInvariant();
            if (!ExtensionesPermitidas.Contains(ext))
            {
                return (false, 400, "Formato de imagen no permitido. Use JPG, PNG o WEBP.", null);
            }

            fotoAnterior = await _cosechasRepository.ObtenerUrlFotoAsync(idCosecha, idUsuario);

            string webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
            string carpetaUploads = Path.Combine(webRoot, "uploads", "cosechas");
            Directory.CreateDirectory(carpetaUploads);

            string nombreArchivo = $"{Guid.NewGuid():N}{ext}";
            string rutaFisica = Path.Combine(carpetaUploads, nombreArchivo);

            await using var stream = new FileStream(rutaFisica, FileMode.Create);
            await dto.Foto.CopyToAsync(stream);

            urlFotoNueva = $"/uploads/cosechas/{nombreArchivo}";
        }

        try
        {
            await _cosechasRepository.ActualizarCosechaAsync(
                idCosecha,
                idUsuario,
                dto.IdProducto,
                dto.ProductoPersonalizado,
                dto.IdVereda,
                dto.UbicacionPersonalizada,
                dto.Cantidad,
                dto.FechaDisponible,
                dto.Descripcion,
                urlFotoNueva
            );

            if (urlFotoNueva is not null && !string.IsNullOrWhiteSpace(fotoAnterior))
            {
                EliminarArchivoSiExiste(fotoAnterior);
            }

            string? urlFotoFinal = urlFotoNueva ?? await _cosechasRepository.ObtenerUrlFotoAsync(idCosecha, idUsuario);
            return (true, 200, "Oferta actualizada correctamente.", new { idCosecha, urlFoto = urlFotoFinal });
        }
        catch (SqlException ex) when (ex.Number == 50040)
        {
            if (urlFotoNueva is not null) EliminarArchivoSiExiste(urlFotoNueva);
            return (false, 403, ex.Message, null);
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            if (urlFotoNueva is not null) EliminarArchivoSiExiste(urlFotoNueva);
            return (false, 400, ex.Message, null);
        }
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> CambiarEstadoAsync(
        int idCosecha,
        int idUsuario,
        CambiarEstadoCosechaRequestDto dto)
    {
        try
        {
            await _cosechasRepository.CambiarEstadoAsync(idCosecha, idUsuario, dto.NuevoEstado);
            return (true, 200, "Estado actualizado correctamente.", new { idCosecha, estado = dto.NuevoEstado });
        }
        catch (SqlException ex) when (ex.Number == 50046)
        {
            return (false, 403, ex.Message, null);
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            return (false, 400, ex.Message, null);
        }
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> EliminarAsync(
        int idCosecha,
        int idUsuario)
    {
        string? fotoActual = await _cosechasRepository.ObtenerUrlFotoAsync(idCosecha, idUsuario);

        try
        {
            await _cosechasRepository.EliminarAsync(idCosecha, idUsuario);
            EliminarArchivoSiExiste(fotoActual);

            return (true, 200, "Oferta eliminada correctamente.", new { idCosecha });
        }
        catch (SqlException ex) when (ex.Number == 50050)
        {
            return (false, 403, ex.Message, null);
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            return (false, 400, ex.Message, null);
        }
    }

    private void EliminarArchivoSiExiste(string? urlFoto)
    {
        if (string.IsNullOrWhiteSpace(urlFoto))
            return;

        string webRoot = _env.WebRootPath ?? Path.Combine(_env.ContentRootPath, "wwwroot");
        string rutaRelativa = urlFoto.TrimStart('/').Replace('/', Path.DirectorySeparatorChar);
        string rutaFisica = Path.Combine(webRoot, rutaRelativa);

        if (File.Exists(rutaFisica))
        {
            try
            {
                File.Delete(rutaFisica);
            }
            catch
            {
                // Si el archivo está bloqueado temporalmente, no interrumpe la operación principal
            }
        }
    }
}