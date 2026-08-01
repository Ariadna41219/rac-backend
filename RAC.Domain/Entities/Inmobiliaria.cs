namespace RAC.Domain.Entities;

public class Inmobiliaria
{
    public int                    Id               { get; set; }
    public string                 RazonSocial      { get; set; } = string.Empty;
    public string                 CUIT             { get; set; } = string.Empty;
    public string                 Email            { get; set; } = string.Empty;
    public string                 Telefono         { get; set; } = string.Empty;
    public string                 Direccion        { get; set; } = string.Empty;
    public EstadoInmobiliaria     Estado           { get; set; } = EstadoInmobiliaria.Pendiente;
    public DateTime               FechaAlta        { get; set; } = DateTime.UtcNow;
    public DateTime?              FechaAprobacion  { get; set; }

    public ICollection<Usuario>            Usuarios          { get; set; } = new List<Usuario>();
    public ICollection<Suscripcion>        Suscripciones     { get; set; } = new List<Suscripcion>();
    public ICollection<BusquedaLog>        BusquedaLogs      { get; set; } = new List<BusquedaLog>();
    public ICollection<ComentarioPrivado>  Comentarios       { get; set; } = new List<ComentarioPrivado>();
    public ICollection<Contrato>           Contratos         { get; set; } = new List<Contrato>();
    public ICollection<ChatPrivadoMensaje> MensajesEnviados  { get; set; } = new List<ChatPrivadoMensaje>();
    public ICollection<ChatPrivadoMensaje> MensajesRecibidos { get; set; } = new List<ChatPrivadoMensaje>();
    public ICollection<ForoPost>           ForoPosts         { get; set; } = new List<ForoPost>();
}
