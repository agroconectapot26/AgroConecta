using System.ComponentModel.DataAnnotations;

namespace AgroConecta.API.Models.Dtos;

public class VeredaDto
{
    public int IdVereda { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activa { get; set; }
}

public class ProductoDto
{
    public int IdProducto { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public class GuardarCatalogoRequestDto
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [MaxLength(100)]
    public string Nombre { get; set; } = string.Empty;

    public bool Activo { get; set; } = true;
}

public class CambiarEstadoCatalogoRequestDto
{
    public bool Activo { get; set; }
}

public class CosechaAdminItemDto
{
    public int IdCosecha { get; set; }
    public int IdUsuario { get; set; }
    public string NombreProductor { get; set; } = string.Empty;
    public string TelefonoProductor { get; set; } = string.Empty;
    public int? IdProducto { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public int? IdVereda { get; set; }
    public string NombreUbicacion { get; set; } = string.Empty;
    public string Cantidad { get; set; } = string.Empty;
    public DateTime FechaDisponible { get; set; }
    public string? Descripcion { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? MotivoModeracion { get; set; }
    public DateTime? FechaModeracion { get; set; }
    public DateTime FechaPublicacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
}

public class ModerarCosechaRequestDto
{
    public string NuevoEstado { get; set; } = "Retirada";

    [MaxLength(250)]
    public string? Motivo { get; set; }
}