namespace AgroConecta.API.Models.Dtos;

public class CatalogoFiltroQueryDto
{
    public int Pagina { get; set; } = 1;
    public int TamanoPagina { get; set; } = 9;
    public string? Texto { get; set; }
    public int? IdProducto { get; set; }
    public string? TextoProducto { get; set; }
    public int? IdVereda { get; set; }
    public string? TextoUbicacion { get; set; }
}

public class CosechaTarjetaDto
{
    public int IdCosecha { get; set; }
    public int? IdProducto { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public int? IdVereda { get; set; }
    public string NombreUbicacion { get; set; } = string.Empty;
    public string Cantidad { get; set; } = string.Empty;
    public DateTime FechaDisponible { get; set; }
    public string? Descripcion { get; set; }
    public string? UrlFoto { get; set; }
    public string NombreProductor { get; set; } = string.Empty;
}

public class CatalogoPaginadoResponseDto
{
    public List<CosechaTarjetaDto> Items { get; set; } = [];
    public int PaginaActual { get; set; }
    public int TamanoPagina { get; set; }
    public int TotalRegistros { get; set; }
    public int TotalPaginas { get; set; }
    public bool TieneAnterior { get; set; }
    public bool TieneSiguiente { get; set; }
}

public class TelefonoContactoDto
{
    public int IdTelefono { get; set; }
    public string NumeroTelefono { get; set; } = string.Empty;
    public string? Etiqueta { get; set; }
}

public class DetalleCosechaDto
{
    public int IdCosecha { get; set; }
    public int IdUsuario { get; set; }
    public int? IdProducto { get; set; }
    public string NombreProducto { get; set; } = string.Empty;
    public int? IdVereda { get; set; }
    public string NombreUbicacion { get; set; } = string.Empty;
    public string Cantidad { get; set; } = string.Empty;
    public DateTime FechaDisponible { get; set; }
    public string? Descripcion { get; set; }
    public string? UrlFoto { get; set; }
    public string Estado { get; set; } = string.Empty;
    public DateTime FechaPublicacion { get; set; }
    public string NombreProductor { get; set; } = string.Empty;
    public string TelefonoPrincipal { get; set; } = string.Empty;
    public List<TelefonoContactoDto> TelefonosSecundarios { get; set; } = [];
}