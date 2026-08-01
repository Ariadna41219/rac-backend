using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace RAC.Infrastructure.Services;

public class MercadoPagoService : IMercadoPagoService
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly AppDbContext       _db;
    private readonly string             _accessToken;

    public MercadoPagoService(IHttpClientFactory httpFactory, AppDbContext db, IConfiguration config)
    {
        _httpFactory = httpFactory;
        _db          = db;
        _accessToken = config["MercadoPago:AccessToken"] ?? "";
    }

    public async Task<SuscripcionCheckoutResponseDto> CrearPreferenciaAsync(int planId, int inmobiliariaId)
    {
        var plan = await _db.Planes.FindAsync(planId)
            ?? throw new KeyNotFoundException("Plan no encontrado.");

        var payload = new
        {
            items = new[]
            {
                new
                {
                    title      = $"RAC — Plan {plan.Nombre}",
                    quantity   = 1,
                    unit_price = (double)plan.PrecioMensual,
                    currency_id = "ARS"
                }
            },
            external_reference = $"{inmobiliariaId}|{planId}",
            back_urls = new
            {
                success = "https://rac.com.ar/suscripcion/exito",
                failure = "https://rac.com.ar/suscripcion/error",
                pending = "https://rac.com.ar/suscripcion/pendiente"
            },
            auto_return         = "approved",
            notification_url    = "https://rac.com.ar/api/webhooks/mercadopago"
        };

        var http    = _httpFactory.CreateClient();
        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        var request = new System.Net.Http.HttpRequestMessage(
            System.Net.Http.HttpMethod.Post,
            "https://api.mercadopago.com/checkout/preferences")
        { Content = content };
        request.Headers.Add("Authorization", $"Bearer {_accessToken}");

        var response = await http.SendAsync(request);
        var json     = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        return new SuscripcionCheckoutResponseDto(
            doc.RootElement.GetProperty("init_point").GetString() ?? "",
            doc.RootElement.GetProperty("id").GetString()         ?? ""
        );
    }

    public async Task ProcesarWebhookAsync(string paymentId)
    {
        // Consultar el pago a MP
        var http    = _httpFactory.CreateClient();
        var request = new System.Net.Http.HttpRequestMessage(
            System.Net.Http.HttpMethod.Get,
            $"https://api.mercadopago.com/v1/payments/{paymentId}");
        request.Headers.Add("Authorization", $"Bearer {_accessToken}");

        var response = await http.SendAsync(request);
        var json     = await response.Content.ReadAsStringAsync();
        using var doc = JsonDocument.Parse(json);

        var status = doc.RootElement.GetProperty("status").GetString();
        if (status != "approved") return;

        var externalRef = doc.RootElement.GetProperty("external_reference").GetString() ?? "";
        var parts = externalRef.Split('|');
        if (parts.Length != 2) return;

        var inmobiliariaId = int.Parse(parts[0]);
        var planId         = int.Parse(parts[1]);

        // Vencer suscripción anterior
        var anterior = await _db.Suscripciones
            .Where(s => s.InmobiliariaId == inmobiliariaId && s.Estado == EstadoSuscripcion.Activa)
            .FirstOrDefaultAsync();
        if (anterior != null) anterior.Estado = EstadoSuscripcion.Vencida;

        // Nueva suscripción activa
        _db.Suscripciones.Add(new Suscripcion
        {
            InmobiliariaId       = inmobiliariaId,
            PlanId               = planId,
            FechaInicio          = DateTime.UtcNow,
            FechaVencimiento     = DateTime.UtcNow.AddMonths(1),
            Estado               = EstadoSuscripcion.Activa,
            MercadoPagoPaymentId = paymentId
        });

        await _db.SaveChangesAsync();
    }
}
