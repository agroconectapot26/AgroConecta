using AgroConecta.API.Models.Dtos;
using AgroConecta.API.Repositories;
using Microsoft.Data.SqlClient;

namespace AgroConecta.API.Services;

public class AdminService
{
    private readonly AdminRepository _adminRepository;

    public AdminService(AdminRepository adminRepository)
    {
        _adminRepository = adminRepository;
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> ListarVeredasAsync(bool soloActivas)
    {
        var veredas = await _adminRepository.ListarVeredasAsync(soloActivas);
        return (true, 200, "Veredas obtenidas correctamente.", veredas);
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> GuardarVeredaAsync(
        GuardarCatalogoRequestDto dto)
    {
        try
        {
            await _adminRepository.GuardarVeredaAsync(dto);
            int code = dto.Id.HasValue ? 200 : 201;
            string msg = dto.Id.HasValue ? "Vereda actualizada correctamente." : "Vereda creada correctamente.";
            return (true, code, msg, null);
        }
        catch (SqlException ex) when (ex.Number >= 50000 || ex.Number == 2627 || ex.Number == 2601)
        {
            string mensaje = (ex.Number == 2627 || ex.Number == 2601)
                ? "Ya existe una vereda con ese nombre."
                : ex.Message;
            return (false, 400, mensaje, null);
        }
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> CambiarEstadoVeredaAsync(
        int idVereda,
        bool activa)
    {
        try
        {
            await _adminRepository.CambiarEstadoVeredaAsync(idVereda, activa);
            return (true, 200, "Estado de vereda actualizado.", new { idVereda, activa });
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            return (false, 400, ex.Message, null);
        }
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> ListarProductosAsync(bool soloActivos)
    {
        var productos = await _adminRepository.ListarProductosAsync(soloActivos);
        return (true, 200, "Productos obtenidos correctamente.", productos);
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> GuardarProductoAsync(
        GuardarCatalogoRequestDto dto)
    {
        try
        {
            await _adminRepository.GuardarProductoAsync(dto);
            int code = dto.Id.HasValue ? 200 : 201;
            string msg = dto.Id.HasValue ? "Producto actualizado correctamente." : "Producto creado correctamente.";
            return (true, code, msg, null);
        }
        catch (SqlException ex) when (ex.Number >= 50000 || ex.Number == 2627 || ex.Number == 2601)
        {
            string mensaje = (ex.Number == 2627 || ex.Number == 2601)
                ? "Ya existe un producto con ese nombre."
                : ex.Message;
            return (false, 400, mensaje, null);
        }
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> CambiarEstadoProductoAsync(
        int idProducto,
        bool activo)
    {
        try
        {
            await _adminRepository.CambiarEstadoProductoAsync(idProducto, activo);
            return (true, 200, "Estado de producto actualizado.", new { idProducto, activo });
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            return (false, 400, ex.Message, null);
        }
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> ListarCosechasAdminAsync(
        string? estado)
    {
        var cosechas = await _adminRepository.ListarCosechasAdminAsync(estado);
        return (true, 200, "Cosechas obtenidas para moderación.", cosechas);
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> ModerarCosechaAsync(
        int idCosecha,
        ModerarCosechaRequestDto dto)
    {
        try
        {
            string estado = string.IsNullOrWhiteSpace(dto.NuevoEstado) ? "Retirada" : dto.NuevoEstado.Trim();
            await _adminRepository.ModerarCosechaAsync(idCosecha, estado, dto.Motivo);
            return (true, 200, "Publicación moderada correctamente.", new
            {
                idCosecha,
                estado,
                motivo = dto.Motivo
            });
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            return (false, 400, ex.Message, null);
        }
    }

}