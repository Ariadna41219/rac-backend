namespace RAC.Application.Interfaces;

public interface IWhatsAppService
{
    Task EnviarMensajeAsync(string telefono, string mensaje);
    Task NotificarBusquedaAsync(string telefono, string dni, string inmobiliaria);
    Task NotificarVencimientoAsync(string telefono, string inquilino, DateTime fechaVencimiento);
    Task NotificarNuevoContratoAsync(string telefono, string inquilino, string propiedad);
}
