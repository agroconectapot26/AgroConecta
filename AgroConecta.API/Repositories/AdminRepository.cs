using System.Data;
using AgroConecta.API.Models.Dtos;
using Microsoft.Data.SqlClient;

namespace AgroConecta.API.Repositories;

public class AdminRepository
{
    private readonly string _connectionString;

    public AdminRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Falta DefaultConnection en appsettings.json");
    }

    public async Task<List<VeredaDto>> ListarVeredasAsync(bool soloActivas)
    {
        var lista = new List<VeredaDto>();

        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_GestionarVereda", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@Accion", SqlDbType.VarChar, 15).Value = "LISTAR";
        cmd.Parameters.Add("@IdVereda", SqlDbType.Int).Value = DBNull.Value;
        cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = DBNull.Value;
        cmd.Parameters.Add("@Activa", SqlDbType.Bit).Value = DBNull.Value;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            bool activa = reader["Activa"] != DBNull.Value && Convert.ToBoolean(reader["Activa"]);
            if (soloActivas && !activa)
                continue;

            lista.Add(new VeredaDto
            {
                IdVereda = Convert.ToInt32(reader["IdVereda"]),
                Nombre = reader["Nombre"]?.ToString() ?? string.Empty,
                Activa = activa
            });
        }

        return lista;
    }

    public async Task GuardarVeredaAsync(GuardarCatalogoRequestDto dto)
    {
        string accion = dto.Id.HasValue ? "EDITAR" : "CREAR";

        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_GestionarVereda", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@Accion", SqlDbType.VarChar, 15).Value = accion;
        cmd.Parameters.Add("@IdVereda", SqlDbType.Int).Value = (object?)dto.Id ?? DBNull.Value;
        cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = dto.Nombre.Trim();
        cmd.Parameters.Add("@Activa", SqlDbType.Bit).Value = dto.Activo;

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task CambiarEstadoVeredaAsync(int idVereda, bool activa)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_GestionarVereda", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@Accion", SqlDbType.VarChar, 15).Value = "ESTADO";
        cmd.Parameters.Add("@IdVereda", SqlDbType.Int).Value = idVereda;
        cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = DBNull.Value;
        cmd.Parameters.Add("@Activa", SqlDbType.Bit).Value = activa;

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<List<ProductoDto>> ListarProductosAsync(bool soloActivos)
    {
        var lista = new List<ProductoDto>();

        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_GestionarProducto", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@Accion", SqlDbType.VarChar, 15).Value = "LISTAR";
        cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = DBNull.Value;
        cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = DBNull.Value;
        cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = DBNull.Value;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            bool activo = reader["Activo"] != DBNull.Value && Convert.ToBoolean(reader["Activo"]);
            if (soloActivos && !activo)
                continue;

            lista.Add(new ProductoDto
            {
                IdProducto = Convert.ToInt32(reader["IdProducto"]),
                Nombre = reader["Nombre"]?.ToString() ?? string.Empty,
                Activo = activo
            });
        }

        return lista;
    }

    public async Task GuardarProductoAsync(GuardarCatalogoRequestDto dto)
    {
        string accion = dto.Id.HasValue ? "EDITAR" : "CREAR";

        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_GestionarProducto", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@Accion", SqlDbType.VarChar, 15).Value = accion;
        cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = (object?)dto.Id ?? DBNull.Value;
        cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = dto.Nombre.Trim();
        cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = dto.Activo;

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task CambiarEstadoProductoAsync(int idProducto, bool activo)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_GestionarProducto", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@Accion", SqlDbType.VarChar, 15).Value = "ESTADO";
        cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = idProducto;
        cmd.Parameters.Add("@Nombre", SqlDbType.VarChar, 100).Value = DBNull.Value;
        cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = activo;

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<List<CosechaAdminItemDto>> ListarCosechasAdminAsync(string? estado)
    {
        var lista = new List<CosechaAdminItemDto>();

        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_ListarCosechasAdmin", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@Estado", SqlDbType.VarChar, 20).Value =
            string.IsNullOrWhiteSpace(estado) ? DBNull.Value : estado.Trim();

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new CosechaAdminItemDto
            {
                IdCosecha = Convert.ToInt32(reader["IdCosecha"]),
                IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                NombreProductor = reader["NombreProductor"]?.ToString() ?? string.Empty,
                TelefonoProductor = reader["TelefonoProductor"]?.ToString() ?? string.Empty,
                IdProducto = reader["IdProducto"] == DBNull.Value ? null : Convert.ToInt32(reader["IdProducto"]),
                NombreProducto = reader["NombreProducto"]?.ToString() ?? string.Empty,
                IdVereda = reader["IdVereda"] == DBNull.Value ? null : Convert.ToInt32(reader["IdVereda"]),
                NombreUbicacion = reader["NombreUbicacion"]?.ToString() ?? string.Empty,
                Cantidad = reader["Cantidad"]?.ToString() ?? string.Empty,
                FechaDisponible = Convert.ToDateTime(reader["FechaDisponible"]),
                Descripcion = reader["Descripcion"] == DBNull.Value ? null : reader["Descripcion"]?.ToString(),
                Estado = reader["Estado"]?.ToString() ?? string.Empty,
                MotivoModeracion = reader["MotivoModeracion"] == DBNull.Value
                    ? null
                    : reader["MotivoModeracion"]?.ToString(),
                FechaModeracion = reader["FechaModeracion"] == DBNull.Value
                    ? null
                    : Convert.ToDateTime(reader["FechaModeracion"]),
                FechaPublicacion = Convert.ToDateTime(reader["FechaPublicacion"]),
                FechaActualizacion = reader["FechaActualizacion"] == DBNull.Value
                    ? null
                    : Convert.ToDateTime(reader["FechaActualizacion"])
            });
        }

        return lista;
    }

    public async Task ModerarCosechaAsync(int idCosecha, string nuevoEstado, string? motivo)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_ModerarCosechaAdmin", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@IdCosecha", SqlDbType.Int).Value = idCosecha;
        cmd.Parameters.Add("@NuevoEstado", SqlDbType.VarChar, 20).Value = nuevoEstado;
        cmd.Parameters.Add("@Motivo", SqlDbType.VarChar, 250).Value =
            string.IsNullOrWhiteSpace(motivo) ? DBNull.Value : motivo.Trim();

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }
}