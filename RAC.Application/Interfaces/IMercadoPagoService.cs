namespace RAC.Application.Interfaces;

public interface IMercadoPagoService
{
    Task<SuscripcionCheckoutResponseDto> CrearPreferenciaAsync(int planId, int inmobiliariaId);
    Task                                 ProcesarWebhookAsync(string paymentId);
}
