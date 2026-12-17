using System.Data;
using AgroConecta.API.Models.Dtos;
using Microsoft.Data.SqlClient;

namespace AgroConecta.API.Repositories;

public class AuthRepository
{
    private readonly string _connectionString;

    public AuthRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Falta DefaultConnection en appsettings.json");
    }

    public async Task<RegistroResultadoDto> RegistrarUsuarioAsync(
        string nombreCompleto,
        string telefono,
        string claveHash,
        int? idVereda,
        string? ubicacionPersonalizada)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_RegistrarUsuario", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@NombreCompleto", SqlDbType.VarChar, 120).Value = nombreCompleto;
        cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 15).Value = telefono;
        cmd.Parameters.Add("@Clave", SqlDbType.VarChar, 255).Value = claveHash;
        cmd.Parameters.Add("@IdVereda", SqlDbType.Int).Value = (object?)idVereda ?? DBNull.Value;
        cmd.Parameters.Add("@UbicacionPersonalizada", SqlDbType.VarChar, 120).Value =
            (object?)ubicacionPersonalizada ?? DBNull.Value;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            return new RegistroResultadoDto
            {
                IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                Mensaje = reader["Mensaje"]?.ToString() ?? "Usuario registrado correctamente."
            };
        }

        throw new InvalidOperationException("No se recibió confirmación al registrar el usuario.");
    }

    public async Task<UsuarioLoginRecord?> ObtenerUsuarioParaLoginAsync(string telefono)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_IniciarSesion", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 15).Value = telefono;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new UsuarioLoginRecord
        {
            IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
            NombreCompleto = reader["NombreCompleto"]?.ToString() ?? string.Empty,
            Telefono = reader["Telefono"]?.ToString() ?? string.Empty,
            Clave = reader["Clave"]?.ToString() ?? string.Empty,
            Rol = reader["Rol"]?.ToString() ?? "Productor",
            IdVereda = reader["IdVereda"] == DBNull.Value ? null : Convert.ToInt32(reader["IdVereda"]),
            NombreVereda = reader["NombreVereda"] == DBNull.Value ? null : reader["NombreVereda"]?.ToString(),
            UbicacionPersonalizada = reader["UbicacionPersonalizada"] == DBNull.Value
                ? null
                : reader["UbicacionPersonalizada"]?.ToString(),
            Activo = reader["Activo"] != DBNull.Value && Convert.ToBoolean(reader["Activo"])
        };
    }

    public async Task<PerfilUsuarioDto?> ObtenerPerfilPorIdAsync(int idUsuario)
    {
        PerfilUsuarioDto? perfil = null;

        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_ObtenerPerfilUsuario", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        if (await reader.ReadAsync())
        {
            perfil = new PerfilUsuarioDto
            {
                IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                NombreCompleto = reader["NombreCompleto"]?.ToString() ?? string.Empty,
                Telefono = reader["Telefono"]?.ToString() ?? string.Empty,
                Rol = reader["Rol"]?.ToString() ?? "Productor",
                IdVereda = reader["IdVereda"] == DBNull.Value ? null : Convert.ToInt32(reader["IdVereda"]),
                NombreVereda = reader["NombreVereda"] == DBNull.Value ? null : reader["NombreVereda"]?.ToString(),
                UbicacionPersonalizada = reader["UbicacionPersonalizada"] == DBNull.Value
                    ? null
                    : reader["UbicacionPersonalizada"]?.ToString(),
                Activo = reader["Activo"] != DBNull.Value && Convert.ToBoolean(reader["Activo"]),
                FechaRegistro = reader["FechaRegistro"] == DBNull.Value
                    ? DateTime.MinValue
                    : Convert.ToDateTime(reader["FechaRegistro"])
            };
        }

        if (perfil is not null)
        {
            perfil.TelefonosSecundarios = await ObtenerTelefonosSecundariosAsync(idUsuario);
        }

        return perfil;
    }

    public async Task<List<TelefonoSecundarioDto>> ObtenerTelefonosSecundariosAsync(int idUsuario)
    {
        var lista = new List<TelefonoSecundarioDto>();

        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand(
            @"SELECT IdTelefono, NumeroTelefono, Etiqueta
              FROM dbo.TelefonosUsuario
              WHERE IdUsuario = @IdUsuario
              ORDER BY IdTelefono ASC;",
            conn);

        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;

        await conn.OpenAsync();
        await using var reader = await cmd.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new TelefonoSecundarioDto
            {
                IdTelefono = Convert.ToInt32(reader["IdTelefono"]),
                NumeroTelefono = reader["NumeroTelefono"]?.ToString() ?? string.Empty,
                Etiqueta = reader["Etiqueta"] == DBNull.Value ? null : reader["Etiqueta"]?.ToString()
            });
        }

        return lista;
    }

    public async Task ActualizarPerfilAsync(
        int idUsuario,
        string nombreCompleto,
        string telefono,
        int? idVereda,
        string? ubicacionPersonalizada,
        bool activo = true)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_ActualizarPerfilUsuario", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
        cmd.Parameters.Add("@NombreCompleto", SqlDbType.VarChar, 120).Value = nombreCompleto.Trim();
        cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 15).Value = telefono.Trim();
        cmd.Parameters.Add("@IdVereda", SqlDbType.Int).Value = (object?)idVereda ?? DBNull.Value;
        cmd.Parameters.Add("@UbicacionPersonalizada", SqlDbType.VarChar, 120).Value =
            string.IsNullOrWhiteSpace(ubicacionPersonalizada) ? DBNull.Value : ubicacionPersonalizada.Trim();
        cmd.Parameters.Add("@Activo", SqlDbType.Bit).Value = activo;

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task AgregarTelefonoSecundarioAsync(int idUsuario, string numeroTelefono, string? etiqueta)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_GestionarTelefonoSecundario", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@Accion", SqlDbType.VarChar, 15).Value = "AGREGAR";
        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
        cmd.Parameters.Add("@IdTelefono", SqlDbType.Int).Value = DBNull.Value;
        cmd.Parameters.Add("@NumeroTelefono", SqlDbType.VarChar, 15).Value = numeroTelefono.Trim();
        cmd.Parameters.Add("@Etiqueta", SqlDbType.VarChar, 50).Value =
            string.IsNullOrWhiteSpace(etiqueta) ? DBNull.Value : etiqueta.Trim();

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task EliminarTelefonoSecundarioAsync(int idUsuario, int idTelefono)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_GestionarTelefonoSecundario", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@Accion", SqlDbType.VarChar, 15).Value = "ELIMINAR";
        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
        cmd.Parameters.Add("@IdTelefono", SqlDbType.Int).Value = idTelefono;
        cmd.Parameters.Add("@NumeroTelefono", SqlDbType.VarChar, 15).Value = DBNull.Value;
        cmd.Parameters.Add("@Etiqueta", SqlDbType.VarChar, 50).Value = DBNull.Value;

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task ActualizarClavePorTelefonoAsync(string telefono, string nuevaClaveHash, int? idVereda = null)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand("dbo.sp_RestablecerContrasena", conn)
        {
            CommandType = CommandType.StoredProcedure
        };

        cmd.Parameters.Add("@Telefono", SqlDbType.VarChar, 15).Value = telefono.Trim();
        cmd.Parameters.Add("@IdVereda", SqlDbType.Int).Value = (object?)idVereda ?? DBNull.Value;
        cmd.Parameters.Add("@NuevaClave", SqlDbType.VarChar, 255).Value = nuevaClaveHash;

        await conn.OpenAsync();
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task ActualizarClavePorIdAsync(int idUsuario, string nuevaClaveHash)
    {
        await using var conn = new SqlConnection(_connectionString);
        await using var cmd = new SqlCommand(
            @"UPDATE dbo.Usuarios
              SET Clave = @Clave
              WHERE IdUsuario = @IdUsuario;",
            conn);

        cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
        cmd.Parameters.Add("@Clave", SqlDbType.VarChar, 255).Value = nuevaClaveHash;

        await conn.OpenAsync();
        int filas = await cmd.ExecuteNonQueryAsync();
        if (filas == 0)
            throw new InvalidOperationException("No fue posible actualizar la contraseña.");
    }
}