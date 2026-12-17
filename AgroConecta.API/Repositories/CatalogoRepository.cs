using System.Data;
using AgroConecta.API.Models.Dtos;
using Microsoft.Data.SqlClient;

namespace AgroConecta.API.Repositories;

public class CatalogoRepository
{
    private readonly string _connectionString;

    public CatalogoRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Falta DefaultConnection en appsettings.json");
    }

    public async Task<CatalogoPaginadoResponseDto> ConsultarCatalogoAsync(CatalogoFiltroQueryDto filtro)
    {
        int pagina = filtro.Pagina < 1 ? 1 : filtro.Pagina;
        int tamanoPagina = filtro.TamanoPagina < 1 ? 9 : filtro.TamanoPagina;

        bool tieneFiltros =
            !string.IsNullOrWhiteSpace(filtro.Texto) ||
            filtro.IdProducto.HasValue ||
            !string.IsNullOrWhiteSpace(filtro.TextoProducto) ||
            filtro.IdVereda.HasValue ||
            !string.IsNullOrWhiteSpace(filtro.TextoUbicacion);

        await using var conn = new SqlConnection(_connectionString);

        if (!tieneFiltros)
        {
            await using var cmd = new SqlCommand("dbo.sp_ListarCosechasPaginadas", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
            cmd.Parameters.Add("@TamanoPagina", SqlDbType.Int).Value = tamanoPagina;

            await conn.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();

            var respuesta = new CatalogoPaginadoResponseDto
            {
                PaginaActual = pagina,
                TamanoPagina = tamanoPagina
            };

            if (await reader.ReadAsync())
            {
                respuesta.PaginaActual = Convert.ToInt32(reader["PaginaActual"]);
                respuesta.TamanoPagina = Convert.ToInt32(reader["TamanoPagina"]);
                respuesta.TotalRegistros = Convert.ToInt32(reader["TotalRegistros"]);
                respuesta.TotalPaginas = Convert.ToInt32(reader["TotalPaginas"]);
                respuesta.TieneAnterior = Convert.ToInt32(reader["TieneAnterior"]) == 1;
                respuesta.TieneSiguiente = Convert.ToInt32(reader["TieneSiguiente"]) == 1;
            }

            if (await reader.NextResultAsync())
            {
                while (await reader.ReadAsync())
                {
                    respuesta.Items.Add(LeerTarjeta(reader));
                }
            }

            return respuesta;
        }
        else
        {
            await using var cmd = new SqlCommand("dbo.sp_BuscarCosechasCatalogo", conn)
            {
                CommandType = CommandType.StoredProcedure
            };

            cmd.Parameters.Add("@TextoBusqueda", SqlDbType.VarChar, 120).Value =
                (object?)NullIfEmpty(filtro.Texto) ?? DBNull.Value;
            cmd.Parameters.Add("@IdProducto", SqlDbType.Int).Value =
                (object?)filtro.IdProducto ?? DBNull.Value;
            cmd.Parameters.Add("@TextoProducto", SqlDbType.VarChar, 100).Value =
                (object?)NullIfEmpty(filtro.TextoProducto) ?? DBNull.Value;
            cmd.Parameters.Add("@IdVereda", SqlDbType.Int).Value =
                (object?)filtro.IdVereda ?? DBNull.Value;
            cmd.Parameters.Add("@TextoUbicacion", SqlDbType.VarChar, 120).Value =
                (object?)NullIfEmpty(filtro.TextoUbicacion) ?? DBNull.Value;
            cmd.Parameters.Add("@Pagina", SqlDbType.Int).Value = pagina;
            cmd.Parameters.Add("@TamanoPagina", SqlDbType.Int).Value = tamanoPagina;

            await conn.OpenAsync();
            await using var reader = await cmd.ExecuteReaderAsync();

            var items = new List<CosechaTarjetaDto>();
            int totalRegistros = 0;
            int paginaActual = pagina;
            int totalPaginas = 1;

            while (await reader.ReadAsync())
            {
                if (items.Count == 0)
                {
                    totalRegistros = Convert.ToInt32(reader["TotalRegistros"]);
                    paginaActual = Convert.ToInt32(reader["PaginaActual"]);
                    totalPaginas = Convert.ToInt32(reader["TotalPaginas"]);
                }

                items.Add(LeerTarjeta(reader));
            }

            return new CatalogoPaginadoResponseDto
            {
                Items = items,
                PaginaActual = paginaActual,
                TamanoPagina = tamanoPagina,
                TotalRegistros = totalRegistros,
                TotalPaginas = totalPaginas,
                TieneAnterior = paginaActual > 1,
                TieneSiguiente = paginaActual < totalPaginas
            };
        }
    }

    public async Task<DetalleCosechaDto?> ObtenerDetalleAsync(int idCosecha)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_ObtenerDetalleCosecha", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@IdCosecha", SqlDbType.Int).Value = idCosecha;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        var detalle = new DetalleCosechaDto
        {
            IdCosecha = Convert.ToInt32(reader["IdCosecha"]),
            IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
            IdProducto = reader["IdProducto"] == DBNull.Value ? null : Convert.ToInt32(reader["IdProducto"]),
            NombreProducto = reader["NombreProducto"]?.ToString() ?? string.Empty,
            IdVereda = reader["IdVereda"] == DBNull.Value ? null : Convert.ToInt32(reader["IdVereda"]),
            NombreUbicacion = reader["NombreUbicacion"]?.ToString() ?? string.Empty,
            Cantidad = reader["Cantidad"]?.ToString() ?? string.Empty,
            FechaDisponible = Convert.ToDateTime(reader["FechaDisponible"]),
            Descripcion = reader["Descripcion"] == DBNull.Value ? null : reader["Descripcion"]?.ToString(),
            UrlFoto = reader["UrlFoto"] == DBNull.Value ? null : reader["UrlFoto"]?.ToString(),
            Estado = reader["Estado"]?.ToString() ?? string.Empty,
            FechaPublicacion = Convert.ToDateTime(reader["FechaPublicacion"]),
            NombreProductor = reader["NombreProductor"]?.ToString() ?? string.Empty,
            TelefonoPrincipal = reader["TelefonoPrincipal"]?.ToString() ?? string.Empty
        };

        if (await reader.NextResultAsync())
        {
            while (await reader.ReadAsync())
            {
                detalle.TelefonosSecundarios.Add(new TelefonoContactoDto
                {
                    IdTelefono = Convert.ToInt32(reader["IdTelefono"]),
                    NumeroTelefono = reader["NumeroTelefono"]?.ToString() ?? string.Empty,
                    Etiqueta = reader["Etiqueta"] == DBNull.Value ? null : reader["Etiqueta"]?.ToString()
                });
            }
        }

        return detalle;
    }

    private static CosechaTarjetaDto LeerTarjeta(SqlDataReader reader) => new()
    {
        IdCosecha = Convert.ToInt32(reader["IdCosecha"]),
        IdProducto = reader["IdProducto"] == DBNull.Value ? null : Convert.ToInt32(reader["IdProducto"]),
        NombreProducto = reader["NombreProducto"]?.ToString() ?? string.Empty,
        IdVereda = reader["IdVereda"] == DBNull.Value ? null : Convert.ToInt32(reader["IdVereda"]),
        NombreUbicacion = reader["NombreUbicacion"]?.ToString() ?? string.Empty,
        Cantidad = reader["Cantidad"]?.ToString() ?? string.Empty,
        FechaDisponible = Convert.ToDateTime(reader["FechaDisponible"]),
        Descripcion = reader["Descripcion"] == DBNull.Value ? null : reader["Descripcion"]?.ToString(),
        UrlFoto = reader["UrlFoto"] == DBNull.Value ? null : reader["UrlFoto"]?.ToString(),
        NombreProductor = reader["NombreProductor"]?.ToString() ?? string.Empty
    };

    private static string? NullIfEmpty(string? valor) =>
        string.IsNullOrWhiteSpace(valor) ? null : valor.Trim();
}