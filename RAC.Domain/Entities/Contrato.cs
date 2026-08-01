namespace RAC.Domain.Entities;

public class Contrato
{
    public int         Id                    { get; set; }
    public int         InquilinoId           { get; set; }
    public Inquilino   Inquilino             { get; set; } = null!;
    public int         InmobiliariaId        { get; set; }
    public Inmobiliaria Inmobiliaria         { get; set; } = null!;

    public DateTime  FechaInicio          { get; set; }
    public DateTime  FechaFin             { get; set; }
    public DateTime? FechaFinAnticipada   { get; set; }
    public decimal   MontoAlquiler        { get; set; }
    public string?   DireccionPropiedad   { get; set; }
    public string?   Observaciones        { get; set; }

    // Archivo de autorización firmada — OBLIGATORIO para activar contrato
    public string?   ArchivoAutorizacionUrl { get; set; }
    public bool      AutorizacionCargada    => !string.IsNullOrEmpty(ArchivoAutorizacionUrl);

    public bool      Activo          { get; set; } = true;
    public DateTime  FechaRegistro   { get; set; } = DateTime.UtcNow;

    public ICollection<Pago> Pagos { get; set; } = new List<Pago>();
}
