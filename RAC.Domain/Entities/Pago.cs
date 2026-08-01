namespace RAC.Domain.Entities;

public class Pago
{
    public int       Id               { get; set; }
    public int       ContratoId       { get; set; }
    public Contrato  Contrato         { get; set; } = null!;
    public decimal   Monto            { get; set; }
    public DateTime  FechaVencimiento { get; set; }
    public DateTime? FechaPago        { get; set; }
    public EstadoPago Estado          { get; set; } = EstadoPago.Pendiente;
    public string?   Observaciones    { get; set; }
}
