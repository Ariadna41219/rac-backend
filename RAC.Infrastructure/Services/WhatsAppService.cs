using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace RAC.Infrastructure.Services;

public class WhatsAppService : IWhatsAppService
{
    private readonly IHttpClientFactory _httpFactory;
    private readonly string             _phoneNumberId;
    private readonly string             _accessToken;

    public WhatsAppService(IHttpClientFactory httpFactory, IConfiguration config)
    {
        _httpFactory   = httpFactory;
        _phoneNumberId = config["WhatsApp:PhoneNumberId"] ?? "";
        _accessToken   = config["WhatsApp:AccessToken"]   ?? "";
    }

    public async Task EnviarMensajeAsync(string telefono, string mensaje)
    {
        var payload = new
        {
            messaging_product = "whatsapp",
            to   = telefono,
            type = "text",
            text = new { body = mensaje }
        };

        var http    = _httpFactory.CreateClient();
        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        var request = new System.Net.Http.HttpRequestMessage(
            System.Net.Http.HttpMethod.Post,
            $"https://graph.facebook.com/v19.0/{_phoneNumberId}/messages")
        { Content = content };
        request.Headers.Add("Authorization", $"Bearer {_accessToken}");
        await http.SendAsync(request);
    }

    public Task NotificarBusquedaAsync(string telefono, string dni, string inmobiliaria) =>
        EnviarMensajeAsync(telefono, $"RAC: {inmobiliaria} realizó una consulta por DNI {dni}.");

    public Task NotificarVencimientoAsync(string telefono, string inquilino, DateTime fecha) =>
        EnviarMensajeAsync(telefono, $"RAC: El contrato de {inquilino} vence el {fecha:dd/MM/yyyy}.");

    public Task NotificarNuevoContratoAsync(string telefono, string inquilino, string propiedad) =>
        EnviarMensajeAsync(telefono, $"RAC: Nuevo contrato registrado — {inquilino} en {propiedad}.");
}
