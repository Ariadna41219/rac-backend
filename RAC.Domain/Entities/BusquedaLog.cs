namespace RAC.Domain.Entities;

public class BusquedaLog
{
    public int          Id             { get; set; }
    public int          InmobiliariaId { get; set; }
    public Inmobiliaria Inmobiliaria   { get; set; } = null!;
    public string       DNIBuscado     { get; set; } = string.Empty;
    public DateTime     Fecha          { get; set; } = DateTime.UtcNow;
    public bool         Exitosa        { get; set; } = true;
}
