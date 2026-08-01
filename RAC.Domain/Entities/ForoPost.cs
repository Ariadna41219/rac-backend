namespace RAC.Domain.Entities;

public class ForoPost
{
    public int          Id              { get; set; }
    public int          ZonaId          { get; set; }
    public Zona         Zona            { get; set; } = null!;
    public int          InmobiliariaId  { get; set; }
    public Inmobiliaria Inmobiliaria    { get; set; } = null!;
    public int          AutorId         { get; set; }
    public Usuario      Autor           { get; set; } = null!;
    public string       Titulo          { get; set; } = string.Empty;
    public string       Contenido       { get; set; } = string.Empty;
    public DateTime     FechaCreacion   { get; set; } = DateTime.UtcNow;
    public bool         Activo          { get; set; } = true;

    public ICollection<ForoComentario> Comentarios { get; set; } = new List<ForoComentario>();
}
