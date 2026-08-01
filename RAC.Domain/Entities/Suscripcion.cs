namespace RAC.Domain.Entities;

public class Suscripcion
{
    public int                Id                       { get; set; }
    public int                InmobiliariaId           { get; set; }
    public Inmobiliaria       Inmobiliaria             { get; set; } = null!;
    public int                PlanId                   { get; set; }
    public Plan               Plan                     { get; set; } = null!;
    public DateTime           FechaInicio              { get; set; }
    public DateTime           FechaVencimiento         { get; set; }
    public EstadoSuscripcion  Estado                   { get; set; } = EstadoSuscripcion.Activa;
    public string?            MercadoPagoPreferenceId  { get; set; }
    public string?            MercadoPagoPaymentId     { get; set; }
}
