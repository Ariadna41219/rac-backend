namespace RAC.Domain.Entities;

/// <summary>Visible únicamente para la inmobiliaria que lo creó.</summary>
public class ComentarioPrivado
{
    public int          Id             { get; set; }
    public int          InquilinoId    { get; set; }
    public Inquilino    Inquilino      { get; set; } = null!;
    public int          InmobiliariaId { get; set; }
    public Inmobiliaria Inmobiliaria   { get; set; } = null!;
    public string       Texto          { get; set; } = string.Empty;
    public DateTime     Fecha          { get; set; } = DateTime.UtcNow;
}
