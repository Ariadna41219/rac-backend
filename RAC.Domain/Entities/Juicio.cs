namespace RAC.Domain.Entities;

public class Juicio
{
    public int          Id                { get; set; }
    public int          InquilinoId       { get; set; }
    public Inquilino    Inquilino         { get; set; } = null!;
    public int          InmobiliariaId    { get; set; }
    public Inmobiliaria Inmobiliaria      { get; set; } = null!;
    public string       Tipo              { get; set; } = string.Empty; // "Desalojo", "Daños", etc.
    public EstadoJuicio Estado            { get; set; } = EstadoJuicio.Activo;
    public DateTime     FechaInicio       { get; set; }
    public DateTime?    FechaFinalizacion { get; set; }
    public string?      NumeroExpediente  { get; set; }
    public string?      Observaciones     { get; set; }
}
