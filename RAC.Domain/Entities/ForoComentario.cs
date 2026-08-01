namespace RAC.Domain.Entities;

public class ForoComentario
{
    public int      Id             { get; set; }
    public int      ForoPostId     { get; set; }
    public ForoPost ForoPost       { get; set; } = null!;
    public int      AutorId        { get; set; }
    public Usuario  Autor          { get; set; } = null!;
    public int      InmobiliariaId { get; set; }
    public string   Contenido      { get; set; } = string.Empty;
    public DateTime FechaCreacion  { get; set; } = DateTime.UtcNow;
}
