using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using AgroConecta.API.Models.Dtos;
using AgroConecta.API.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.IdentityModel.Tokens;

namespace AgroConecta.API.Services;

public class AuthService
{
    private readonly AuthRepository _authRepository;
    private readonly IConfiguration _configuration;
    private readonly IMemoryCache _cache;

    public AuthService(AuthRepository authRepository, IConfiguration configuration, IMemoryCache cache)
    {
        _authRepository = authRepository;
        _configuration = configuration;
        _cache = cache;
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> RegistrarAsync(RegistroRequestDto dto)
    {
        if (dto.IdVereda is null && string.IsNullOrWhiteSpace(dto.UbicacionPersonalizada))
        {
            return (false, 400, "Debe seleccionar una vereda o ingresar una ubicación.", null);
        }

        string claveHash = BCrypt.Net.BCrypt.HashPassword(dto.Clave);

        try
        {
            var resultado = await _authRepository.RegistrarUsuarioAsync(
                dto.NombreCompleto,
                dto.Telefono,
                claveHash,
                dto.IdVereda,
                dto.UbicacionPersonalizada
            );

            return (true, 201, resultado.Mensaje, new { resultado.IdUsuario });
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            return (false, 400, ex.Message, null);
        }
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> LoginAsync(LoginRequestDto dto)
    {
        string telefonoLimpio = dto.Telefono.Trim();
        var usuario = await _authRepository.ObtenerUsuarioParaLoginAsync(telefonoLimpio);

        if (usuario is null || !usuario.Activo)
        {
            return (false, 401, "Celular o contraseña incorrectos.", null);
        }

        bool claveValida = BCrypt.Net.BCrypt.Verify(dto.Clave, usuario.Clave);
        if (!claveValida)
        {
            return (false, 401, "Celular o contraseña incorrectos.", null);
        }

        var (token, expiracion) = GenerarJwt(usuario);

        return (true, 200, "Inicio de sesión exitoso.", new
        {
            token,
            expiracion,
            usuario = new
            {
                usuario.IdUsuario,
                usuario.NombreCompleto,
                usuario.Telefono,
                usuario.Rol,
                usuario.IdVereda,
                usuario.NombreVereda,
                usuario.UbicacionPersonalizada
            }
        });
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> SolicitarRecuperacionAsync(
        SolicitarRecuperacionRequestDto dto)
    {
        string telefono = dto.Telefono.Trim();
        var usuario = await _authRepository.ObtenerUsuarioParaLoginAsync(telefono);

        if (usuario is null || !usuario.Activo)
        {
            return (false, 404, "No existe una cuenta activa asociada a ese número de celular.", null);
        }

        string codigo = RandomNumberGenerator.GetInt32(100000, 1000000).ToString();
        DateTime expiraEn = DateTime.UtcNow.AddMinutes(10);
        string cacheKey = $"rec_clave_{telefono}";

        _cache.Set(cacheKey, (Codigo: codigo, ExpiraEn: expiraEn), expiraEn);

        return (true, 200, "Código temporal de recuperación generado (válido por 10 minutos).", new
        {
            telefono,
            codigoTemporal = codigo,
            expiraEn
        });
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> RestablecerContrasenaAsync(
        RestablecerContrasenaRequestDto dto)
    {
        string telefono = dto.Telefono.Trim();
        string codigoIngresado = dto.Codigo.Trim();
        string cacheKey = $"rec_clave_{telefono}";

        if (!_cache.TryGetValue(cacheKey, out (string Codigo, DateTime ExpiraEn) entrada))
        {
            return (false, 400, "El código de recuperación no existe o ha expirado.", null);
        }

        if (DateTime.UtcNow > entrada.ExpiraEn)
        {
            _cache.Remove(cacheKey);
            return (false, 400, "El código de recuperación ha expirado. Solicita uno nuevo.", null);
        }

        if (!string.Equals(entrada.Codigo, codigoIngresado, StringComparison.Ordinal))
        {
            return (false, 400, "El código de recuperación ingresado es incorrecto.", null);
        }

        try
        {
            string nuevoHash = BCrypt.Net.BCrypt.HashPassword(dto.NuevaClave);
            await _authRepository.ActualizarClavePorTelefonoAsync(telefono, nuevoHash);
            _cache.Remove(cacheKey);

            return (true, 200, "Contraseña restablecida correctamente. Ya puedes iniciar sesión.", null);
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            return (false, 400, ex.Message, null);
        }
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> ObtenerPerfilAsync(int idUsuario)
    {
        var perfil = await _authRepository.ObtenerPerfilPorIdAsync(idUsuario);
        if (perfil is null)
            return (false, 404, "Perfil de usuario no encontrado.", null);

        return (true, 200, "Perfil obtenido correctamente.", perfil);
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> ActualizarPerfilAsync(
        int idUsuario,
        ActualizarPerfilRequestDto dto)
    {
        if (dto.IdVereda is null && string.IsNullOrWhiteSpace(dto.UbicacionPersonalizada))
        {
            return (false, 400, "Debe seleccionar una vereda o ingresar una ubicación.", null);
        }

        try
        {
            await _authRepository.ActualizarPerfilAsync(
                idUsuario,
                dto.NombreCompleto,
                dto.Telefono,
                dto.IdVereda,
                dto.UbicacionPersonalizada,
                activo: true
            );

            var perfilActualizado = await _authRepository.ObtenerPerfilPorIdAsync(idUsuario);
            return (true, 200, "Perfil actualizado correctamente.", perfilActualizado);
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            return (false, 400, ex.Message, null);
        }
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> AgregarTelefonoSecundarioAsync(
        int idUsuario,
        AgregarTelefonoSecundarioRequestDto dto)
    {
        try
        {
            await _authRepository.AgregarTelefonoSecundarioAsync(idUsuario, dto.NumeroTelefono, dto.Etiqueta);
            var telefonos = await _authRepository.ObtenerTelefonosSecundariosAsync(idUsuario);
            return (true, 201, "Teléfono secundario agregado.", telefonos);
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            return (false, 400, ex.Message, null);
        }
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> EliminarTelefonoSecundarioAsync(
        int idUsuario,
        int idTelefono)
    {
        try
        {
            await _authRepository.EliminarTelefonoSecundarioAsync(idUsuario, idTelefono);
            var telefonos = await _authRepository.ObtenerTelefonosSecundariosAsync(idUsuario);
            return (true, 200, "Teléfono secundario eliminado.", telefonos);
        }
        catch (SqlException ex) when (ex.Number >= 50000)
        {
            return (false, 400, ex.Message, null);
        }
    }

    public async Task<(bool Ok, int StatusCode, string Mensaje, object? Data)> CambiarContrasenaPerfilAsync(
        int idUsuario,
        CambiarContrasenaPerfilRequestDto dto)
    {
        var perfil = await _authRepository.ObtenerPerfilPorIdAsync(idUsuario);
        if (perfil is null)
            return (false, 404, "Usuario no encontrado.", null);

        var usuarioLogin = await _authRepository.ObtenerUsuarioParaLoginAsync(perfil.Telefono);
        if (usuarioLogin is null || !BCrypt.Net.BCrypt.Verify(dto.ClaveActual, usuarioLogin.Clave))
        {
            return (false, 400, "La contraseña actual no es correcta.", null);
        }

        string nuevoHash = BCrypt.Net.BCrypt.HashPassword(dto.NuevaClave);
        await _authRepository.ActualizarClavePorIdAsync(idUsuario, nuevoHash);

        return (true, 200, "Contraseña actualizada correctamente.", null);
    }

    private (string Token, DateTime Expiracion) GenerarJwt(UsuarioLoginRecord usuario)
    {
        string key = _configuration["Jwt:Key"]
            ?? throw new InvalidOperationException("Falta Jwt:Key en appsettings.json");
        string issuer = _configuration["Jwt:Issuer"] ?? "AgroConecta.API";
        string audience = _configuration["Jwt:Audience"] ?? "AgroConecta.Client";
        int expireHours = int.TryParse(_configuration["Jwt:ExpireHours"], out int h) ? h : 12;

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new(ClaimTypes.Name, usuario.NombreCompleto),
            new(ClaimTypes.MobilePhone, usuario.Telefono),
            new(ClaimTypes.Role, usuario.Rol)
        };

        var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
        var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);
        var expiracion = DateTime.UtcNow.AddHours(expireHours);

        var tokenDescriptor = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: expiracion,
            signingCredentials: credentials
        );

        string token = new JwtSecurityTokenHandler().WriteToken(tokenDescriptor);
        return (token, expiracion);
    }
}