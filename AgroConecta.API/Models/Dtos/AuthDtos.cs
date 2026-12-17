using System.ComponentModel.DataAnnotations;

namespace AgroConecta.API.Models.Dtos;

public class RegistroRequestDto
{
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [MaxLength(120)]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El número de celular es obligatorio.")]
    [MinLength(10, ErrorMessage = "El celular debe tener al menos 10 dígitos.")]
    [MaxLength(15)]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    [MinLength(4, ErrorMessage = "La contraseña debe tener al menos 4 caracteres.")]
    public string Clave { get; set; } = string.Empty;

    public int? IdVereda { get; set; }

    [MaxLength(120)]
    public string? UbicacionPersonalizada { get; set; }
}

public class RegistroResultadoDto
{
    public int IdUsuario { get; set; }
    public string Mensaje { get; set; } = string.Empty;
}

public class LoginRequestDto
{
    [Required(ErrorMessage = "El número de celular es obligatorio.")]
    [MinLength(10, ErrorMessage = "El celular debe tener al menos 10 dígitos.")]
    [MaxLength(15)]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "La contraseña es obligatoria.")]
    public string Clave { get; set; } = string.Empty;
}

public class UsuarioLoginRecord
{
    public int IdUsuario { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Clave { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public int? IdVereda { get; set; }
    public string? NombreVereda { get; set; }
    public string? UbicacionPersonalizada { get; set; }
    public bool Activo { get; set; }
}

public class SolicitarRecuperacionRequestDto
{
    [Required(ErrorMessage = "El número de celular es obligatorio.")]
    [MinLength(10, ErrorMessage = "El celular debe tener al menos 10 dígitos.")]
    [MaxLength(15)]
    public string Telefono { get; set; } = string.Empty;
}

public class RestablecerContrasenaRequestDto
{
    [Required(ErrorMessage = "El número de celular es obligatorio.")]
    [MinLength(10, ErrorMessage = "El celular debe tener al menos 10 dígitos.")]
    [MaxLength(15)]
    public string Telefono { get; set; } = string.Empty;

    [Required(ErrorMessage = "El código de recuperación es obligatorio.")]
    [StringLength(6, MinimumLength = 6, ErrorMessage = "El código debe tener 6 dígitos.")]
    public string Codigo { get; set; } = string.Empty;

    [Required(ErrorMessage = "La nueva contraseña es obligatoria.")]
    [MinLength(4, ErrorMessage = "La contraseña debe tener al menos 4 caracteres.")]
    public string NuevaClave { get; set; } = string.Empty;
}

public class TelefonoSecundarioDto
{
    public int IdTelefono { get; set; }
    public string NumeroTelefono { get; set; } = string.Empty;
    public string? Etiqueta { get; set; }
}

public class AgregarTelefonoSecundarioRequestDto
{
    [Required(ErrorMessage = "El número de celular es obligatorio.")]
    [MinLength(10, ErrorMessage = "El celular debe tener al menos 10 dígitos.")]
    [MaxLength(15)]
    public string NumeroTelefono { get; set; } = string.Empty;

    [MaxLength(50)]
    public string? Etiqueta { get; set; }
}

public class PerfilUsuarioDto
{
    public int IdUsuario { get; set; }
    public string NombreCompleto { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;
    public string Rol { get; set; } = string.Empty;
    public int? IdVereda { get; set; }
    public string? NombreVereda { get; set; }
    public string? UbicacionPersonalizada { get; set; }
    public bool Activo { get; set; }
    public DateTime FechaRegistro { get; set; }
    public List<TelefonoSecundarioDto> TelefonosSecundarios { get; set; } = [];
}

public class ActualizarPerfilRequestDto
{
    [Required(ErrorMessage = "El nombre completo es obligatorio.")]
    [MaxLength(120)]
    public string NombreCompleto { get; set; } = string.Empty;

    [Required(ErrorMessage = "El número de celular es obligatorio.")]
    [MinLength(10, ErrorMessage = "El celular debe tener al menos 10 dígitos.")]
    [MaxLength(15)]
    public string Telefono { get; set; } = string.Empty;

    public int? IdVereda { get; set; }

    [MaxLength(120)]
    public string? UbicacionPersonalizada { get; set; }
}

public class CambiarContrasenaPerfilRequestDto
{
    [Required(ErrorMessage = "La contraseña actual es obligatoria.")]
    public string ClaveActual { get; set; } = string.Empty;

    [Required(ErrorMessage = "La nueva contraseña es obligatoria.")]
    [MinLength(4, ErrorMessage = "La nueva contraseña debe tener al menos 4 caracteres.")]
    public string NuevaClave { get; set; } = string.Empty;
}