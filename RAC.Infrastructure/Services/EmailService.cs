using Microsoft.Extensions.Configuration;
using RAC.Application.Interfaces;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace RAC.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _configuration;

    public EmailService(
        IHttpClientFactory httpClientFactory,
        IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        _configuration = configuration;
    }

    public async Task NotificarNuevoRegistroAsync(
        string razonSocial,
        string cuit,
        string email,
        string telefono)
    {
        var destinatario = _configuration["Resend:AdminEmail"]
            ?? throw new InvalidOperationException(
                "Resend:AdminEmail no configurado.");

        var html = $"""
            <h2>Nueva inmobiliaria pendiente</h2>

            <p>Se registró una nueva inmobiliaria en RAC.</p>

            <p><strong>Razón social:</strong> {razonSocial}</p>
            <p><strong>CUIT:</strong> {cuit}</p>
            <p><strong>Email:</strong> {email}</p>
            <p><strong>Teléfono:</strong> {telefono}</p>

            <p>Ingresá al panel de administración para aprobarla o rechazarla.</p>
            """;

        await EnviarAsync(
            destinatario,
            "RAC - Nueva inmobiliaria pendiente",
            html);
    }

    public async Task NotificarResultadoRegistroAsync(
        string email,
        string razonSocial,
        bool aprobado)
    {
        /*
         * Mientras usamos onboarding@resend.dev sin dominio propio,
         * mandamos la prueba al email autorizado de Resend.
         *
         * Cuando tengas dominio propio, cambiamos destinatario por:
         * email
         */
        var destinatario = _configuration["Resend:AdminEmail"]
            ?? throw new InvalidOperationException(
                "Resend:AdminEmail no configurado.");

        var asunto = aprobado
            ? "RAC - Registro aprobado"
            : "RAC - Registro rechazado";

        var html = aprobado
            ? $"""
                <h2>Registro aprobado</h2>

                <p>La inmobiliaria <strong>{razonSocial}</strong>
                fue aprobada correctamente.</p>

                <p>Ya podés iniciar sesión en RAC.</p>

                <p>Email del usuario: {email}</p>
                """
            : $"""
                <h2>Registro rechazado</h2>

                <p>El registro de <strong>{razonSocial}</strong>
                fue rechazado.</p>

                <p>Email del usuario: {email}</p>
                """;

        await EnviarAsync(destinatario, asunto, html);
    }

    private async Task EnviarAsync(
        string destinatario,
        string asunto,
        string html)
    {
        var apiKey = _configuration["Resend:ApiKey"]
            ?? throw new InvalidOperationException(
                "Resend:ApiKey no configurada.");

        var client = _httpClientFactory.CreateClient();

        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", apiKey);

        var payload = new
        {
            from = "RAC <onboarding@resend.dev>",
            to = new[] { destinatario },
            subject = asunto,
            html
        };

        var response = await client.PostAsJsonAsync(
            "https://api.resend.com/emails",
            payload);

        if (!response.IsSuccessStatusCode)
        {
            var error = await response.Content.ReadAsStringAsync();

            throw new InvalidOperationException(
                $"Error enviando email con Resend: {error}");
        }
    }
}
