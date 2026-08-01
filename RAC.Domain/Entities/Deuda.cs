namespace RAC.Domain.Entities;

public class Deuda
{
    public int          Id              { get; set; }
    public int          InquilinoId     { get; set; }
    public Inquilino    Inquilino       { get; set; } = null!;
    public int          InmobiliariaId  { get; set; }
    public Inmobiliaria Inmobiliaria    { get; set; } = null!;
    public decimal      Monto           { get; set; }
    public string       Origen          { get; set; } = string.Empty; // "Alquiler", "Servicios", etc.
    public string?      Descripcion     { get; set; }
    public DateTime     FechaRegistro   { get; set; } = DateTime.UtcNow;
    public bool         Cancelada       { get; set; } = false;
}
