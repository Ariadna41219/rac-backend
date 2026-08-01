namespace RAC.Domain.Entities;

public class ChatPrivadoMensaje
{
    public int          Id                     { get; set; }
    public int          InmobiliariaOrigenId   { get; set; }
    public Inmobiliaria InmobiliariaOrigen     { get; set; } = null!;
    public int          InmobiliariaDestinoId  { get; set; }
    public Inmobiliaria InmobiliariaDestino    { get; set; } = null!;
    public int          AutorId                { get; set; }
    public Usuario      Autor                  { get; set; } = null!;
    public string       Contenido              { get; set; } = string.Empty;
    public DateTime     Fecha                  { get; set; } = DateTime.UtcNow;
    public bool         Leido                  { get; set; } = false;
}
