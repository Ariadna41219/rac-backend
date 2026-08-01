namespace RAC.Domain.Entities;

public class Plan
{
    public int     Id                        { get; set; }
    public string  Nombre                    { get; set; } = string.Empty;
    public int     LimiteBusquedasMensuales  { get; set; } // -1 = ilimitado
    public bool    NotificacionesWhatsApp    { get; set; }
    public bool    ChatPrivado               { get; set; }
    public bool    ForosHabilitados          { get; set; }
    public decimal PrecioMensual             { get; set; }

    public ICollection<Suscripcion> Suscripciones { get; set; } = new List<Suscripcion>();
}
