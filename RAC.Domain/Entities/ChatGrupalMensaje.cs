namespace RAC.Domain.Entities;

public class ChatGrupalMensaje
{
    public int          Id             { get; set; }
    public int          ZonaId         { get; set; }
    public Zona         Zona           { get; set; } = null!;
    public int          InmobiliariaId { get; set; }
    public Inmobiliaria Inmobiliaria   { get; set; } = null!;
    public int          AutorId        { get; set; }
    public Usuario      Autor          { get; set; } = null!;
    public string       Contenido      { get; set; } = string.Empty;
    public DateTime     Fecha          { get; set; } = DateTime.UtcNow;
}
