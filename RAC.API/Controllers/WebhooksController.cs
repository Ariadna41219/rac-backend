using Microsoft.Extensions.Logging;

namespace RAC.API.Controllers;

[ApiController]
[Route("api/webhooks")]
public class WebhooksController : ControllerBase
{
    private readonly IMercadoPagoService   _mp;
    private readonly ILogger<WebhooksController> _logger;

    public WebhooksController(IMercadoPagoService mp, ILogger<WebhooksController> logger)
    {
        _mp     = mp;
        _logger = logger;
    }

    /// <summary>Webhook de Mercado Pago para confirmar pagos.</summary>
    [HttpPost("mercadopago")]
    public async Task<IActionResult> MercadoPago(
        [FromQuery] string? type,
        [FromQuery] string? data_id)
    {
        if (type == "payment" && !string.IsNullOrEmpty(data_id))
        {
            try   { await _mp.ProcesarWebhookAsync(data_id); }
            catch (Exception ex) { _logger.LogError(ex, "Error procesando webhook MercadoPago: {PaymentId}", data_id); }
        }
        return Ok(); // Siempre 200 para que MP no reintente
    }
}
