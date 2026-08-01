using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace RAC.API.Hubs;

/// <summary>
/// Hub de chat privado entre inmobiliarias.
/// Cada inmobiliaria se une a su propio grupo al conectarse.
/// Cliente: connection.invoke("EnviarMensajePrivado", "5", "Hola!")
/// Evento recibido: "MensajePrivado" con { origenId, autor, contenido, fecha }
/// </summary>
[Authorize]
public class ChatPrivadoHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        var inmobiliariaId = Context.User?.FindFirstValue("inmobiliariaId");
        if (!string.IsNullOrEmpty(inmobiliariaId))
            await Groups.AddToGroupAsync(Context.ConnectionId, $"inm_{inmobiliariaId}");

        await base.OnConnectedAsync();
    }

    public async Task EnviarMensajePrivado(string inmobiliariaDestinoId, string contenido)
    {
        if (string.IsNullOrWhiteSpace(contenido)) return;

        var origenId = Context.User?.FindFirstValue("inmobiliariaId");
        var autor    = Context.User?.FindFirstValue(ClaimTypes.Name);

        var mensaje = new
        {
            OrigenId  = origenId,
            Autor     = autor,
            Contenido = contenido,
            Fecha     = DateTime.UtcNow
        };

        await Clients.Group($"inm_{inmobiliariaDestinoId}").SendAsync("MensajePrivado", mensaje);
        await Clients.Caller.SendAsync("MensajePrivado", mensaje); // eco al emisor
    }

    public async Task MarcarLeido(string inmobiliariaOrigenId)
    {
        await Clients.Group($"inm_{inmobiliariaOrigenId}").SendAsync("MensajesLeidos",
            Context.User?.FindFirstValue("inmobiliariaId"));
    }
}
