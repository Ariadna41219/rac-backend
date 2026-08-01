namespace RAC.Domain.Entities;

public class Zona
{
    public int     Id          { get; set; }
    public string  Nombre      { get; set; } = string.Empty;
    public string? Descripcion { get; set; }
    public bool    Activa      { get; set; } = true;

    public ICollection<ForoPost>          ForoPosts    { get; set; } = new List<ForoPost>();
    public ICollection<ChatGrupalMensaje> ChatMensajes { get; set; } = new List<ChatGrupalMensaje>();
}
