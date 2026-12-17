using System.ComponentModel.DataAnnotations;

namespace AgroConecta.API.Models.Dtos;

public class CrearCosechaRequestDto
{
    public int? IdProducto { get; set; }

    [MaxLength(100)]
    public string? ProductoPersonalizado { get; set; }

    public int? IdVereda { get; set; }

    [MaxLength(120)]
    public string? UbicacionPersonalizada { get; set; }

    [Required(ErrorMessage = "La cantidad y unidad son obligatorias.")]
    [MaxLength(60)]
    public string Cantidad { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha disponible es obligatoria.")]
    public DateTime FechaDisponible { get; set; }

    [MaxLength(300)]
    public string? Descripcion { get; set; }

    public IFormFile? Foto { get; set; }
}

public class CosechaProductorItemDto
{
    public int IdCosecha { get; set; }
    public int IdUsuario { get; set; }
    public int? IdProducto { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public bool EsProductoPersonalizado { get; set; }
    public int? IdVereda { get; set; }
    public string NombreUbicacion { get; set; } = string.Empty;
    public bool EsUbicacionPersonalizada { get; set; }
    public string Cantidad { get; set; } = string.Empty;
    public DateTime FechaDisponible { get; set; }
    public string? Descripcion { get; set; }
    public string? UrlFoto { get; set; }
    public string Estado { get; set; } = string.Empty;
    public string? MotivoModeracion { get; set; }
    public DateTime FechaPublicacion { get; set; }
    public DateTime? FechaActualizacion { get; set; }
}

public class EditarCosechaRequestDto
{
    public int? IdProducto { get; set; }

    [MaxLength(100)]
    public string? ProductoPersonalizado { get; set; }

    public int? IdVereda { get; set; }

    [MaxLength(120)]
    public string? UbicacionPersonalizada { get; set; }

    [Required(ErrorMessage = "La cantidad y unidad son obligatorias.")]
    [MaxLength(60)]
    public string Cantidad { get; set; } = string.Empty;

    [Required(ErrorMessage = "La fecha disponible es obligatoria.")]
    public DateTime FechaDisponible { get; set; }

    [MaxLength(300)]
    public string? Descripcion { get; set; }

    public IFormFile? Foto { get; set; }
}

public class CambiarEstadoCosechaRequestDto
{
    [Required(ErrorMessage = "El nuevo estado es obligatorio.")]
    public string NuevoEstado { get; set; } = string.Empty;
}