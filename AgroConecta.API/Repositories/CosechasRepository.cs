using System.Data;
using AgroConecta.API.Models.Dtos;
using Microsoft.Data.SqlClient;

namespace AgroConecta.API.Repositories;

public class CosechasRepository
{
    private readonly string _connectionString;

    public CosechasRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Falta DefaultConnection en appsettings.json");
    }

    public async Task<int> PublicarCosechaAsync(
        int idUsuario,
        int? idProducto,
        string? productoPersonalizado,
        int? idVereda,
        string? ubicacionPersonalizada,
        string cantidad,
        DateTime fechaDisponible,
        string? descripcion,
        string? urlFoto)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_PublicarCosecha", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
        cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = (object?)idProducto ?? DBNull.Value;
        cmd.Parameters.Add("@ProductoPersonalizado", SqlDbType.VarChar, 100).Value =
            (object?)productoPersonalizado ?? DBNull.Value;
        cmd.Parameters.Add("@IdVereda", SqlDbType.Int).Value = (object?)idVereda ?? DBNull.Value;
        cmd.Parameters.Add("@UbicacionPersonalizada", SqlDbType.VarChar, 120).Value =
            (object?)ubicacionPersonalizada ?? DBNull.Value;
        cmd.Parameters.Add("@Cantidad", SqlDbType.VarChar, 60).Value = cantidad;
        cmd.Parameters.Add("@FechaDisponible", SqlDbType.Date).Value = fechaDisponible.Date;
        cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 300).Value =
            (object?)descripcion ?? DBNull.Value;
        cmd.Parameters.Add("@UrlFoto", SqlDbType.VarChar, 255).Value =
            (object?)urlFoto ?? DBNull.Value;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return Convert.ToInt32(reader["IdCosecha"]);
        }

        throw new InvalidOperationException("No se obtuvo confirmación al publicar la cosecha.");
    }

    public async Task<List<CosechaProductorItemDto>> ListarPorProductorAsync(int idUsuario)
    {
        var lista = new List<CosechaProductorItemDto>();

        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_ListarCosechasPorProductor", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new CosechaProductorItemDto
            {
                IdCosecha = Convert.ToInt32(reader["IdCosecha"]),
                IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                IdProducto = reader["IdProducto"] == DBNull.Value ? null : Convert.ToInt32(reader["IdProducto"]),
                NombreProducto = reader["NombreProducto"]?.ToString() ?? string.Empty,
                EsProductoPersonalizado = reader["EsProductoPersonalizado"] != DBNull.Value &&
                    Convert.ToBoolean(reader["EsProductoPersonalizado"]),
                IdVereda = reader["IdVereda"] == DBNull.Value ? null : Convert.ToInt32(reader["IdVereda"]),
                NombreUbicacion = reader["NombreUbicacion"]?.ToString() ?? string.Empty,
                EsUbicacionPersonalizada = reader["EsUbicacionPersonalizada"] != DBNull.Value &&
                    Convert.ToBoolean(reader["EsUbicacionPersonalizada"]),
                Cantidad = reader["Cantidad"]?.ToString() ?? string.Empty,
                FechaDisponible = Convert.ToDateTime(reader["FechaDisponible"]),
                Descripcion = reader["Descripcion"] == DBNull.Value ? null : reader["Descripcion"]?.ToString(),
                UrlFoto = reader["UrlFoto"] == DBNull.Value ? null : reader["UrlFoto"]?.ToString(),
                Estado = reader["Estado"]?.ToString() ?? "Disponible",
                MotivoModeracion = reader["MotivoModeracion"] == DBNull.Value
                    ? null
                    : reader["MotivoModeracion"]?.ToString(),
                FechaPublicacion = Convert.ToDateTime(reader["FechaPublicacion"]),
                FechaActualizacion = reader["FechaActualizacion"] == DBNull.Value
                    ? null
                    : Convert.ToDateTime(reader["FechaActualizacion"])
            });
        }

        return lista;
    }


    public async Task ActualizarCosechaAsync(
        int idCosecha,
        int idUsuario,
        int? idProducto,
        string? productoPersonalizado,
        int? idVereda,
        string? ubicacionPersonalizada,
        string cantidad,
        DateTime fechaDisponible,
        string? descripcion,
        string? urlFoto)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_ActualizarCosecha", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@IdCosecha", SqlDbType.Int).Value = idCosecha;
        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
        cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value = (object?)idProducto ?? DBNull.Value;
        cmd.Parameters.Add("@ProductoPersonalizado", SqlDbType.VarChar, 100).Value =
            (object?)productoPersonalizado ?? DBNull.Value;
        cmd.Parameters.Add("@IdVereda", SqlDbType.Int).Value = (object?)idVereda ?? DBNull.Value;
        cmd.Parameters.Add("@UbicacionPersonalizada", SqlDbType.VarChar, 120).Value =
            (object?)ubicacionPersonalizada ?? DBNull.Value;
        cmd.Parameters.Add("@Cantidad", SqlDbType.VarChar, 60).Value = cantidad;
        cmd.Parameters.Add("@FechaDisponible", SqlDbType.Date).Value = fechaDisponible.Date;
        cmd.Parameters.Add("@Descripcion", SqlDbType.VarChar, 300).Value =
            (object?)descripcion ?? DBNull.Value;
        cmd.Parameters.Add("@UrlFoto", SqlDbType.VarChar, 255).Value =
            (object?)urlFoto ?? DBNull.Value;

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task CambiarEstadoAsync(int idCosecha, int idUsuario, string nuevoEstado)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_CambiarEstadoCosecha", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@IdCosecha", SqlDbType.Int).Value = idCosecha;
        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
        cmd.Parameters.Add("@NuevoEstado", SqlDbType.VarChar, 20).Value = nuevoEstado;

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task EliminarAsync(int idCosecha, int idUsuario)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_EliminarCosecha", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@IdCosecha", SqlDbType.Int).Value = idCosecha;
        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<string?> ObtenerUrlFotoAsync(int idCosecha, int idUsuario)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand(
            "SELECT UrlFoto FROM dbo.Cosechas WHERE IdCosecha = @IdCosecha AND IdUsuario = @IdUsuario;",
            conn);

        cmd.Parameters.Add("@IdCosecha", SqlDbType.Int).Value = idCosecha;
        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;

        await conn.OpenAsync();
        object? result = await cmd.ExecuteScalarAsync();
        return result is null || result == DBNull.Value ? null : result.ToString();
    }
}