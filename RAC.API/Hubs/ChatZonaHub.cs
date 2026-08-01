using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace RAC.API.Hubs;

/// <summary>
/// Hub de chat grupal por zona.
/// Cliente: connection.invoke("UnirseAZona", "4")
///          connection.invoke("EnviarMensaje", "4", "Hola a todos!")
/// Evento recibido: "NuevoMensaje" con { zonaId, autor, contenido, fecha }
/// </summary>
[Authorize]
public class ChatZonaHub : Hub
{
    public async Task UnirseAZona(string zonaId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, $"zona_{zonaId}");
        await Clients.Group($"zona_{zonaId}").SendAsync("UsuarioConectado", new
        {
            Nombre         = Context.User?.FindFirstValue(ClaimTypes.Name),
            InmobiliariaId = Context.User?.FindFirstValue("inmobiliariaId"),
            ZonaId         = zonaId
        });
    }

    public async Task EnviarMensaje(string zonaId, string contenido)
    {
        if (string.IsNullOrWhiteSpace(contenido)) return;

        await Clients.Group($"zona_{zonaId}").SendAsync("NuevoMensaje", new
        {
            ZonaId         = zonaId,
            Autor          = Context.User?.FindFirstValue(ClaimTypes.Name),
            InmobiliariaId = Context.User?.FindFirstValue("inmobiliariaId"),
            Contenido      = contenido,
            Fecha          = DateTime.UtcNow
        });
    }

    public async Task AbandonarZona(string zonaId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"zona_{zonaId}");
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await base.OnDisconnectedAsync(exception);
    }
}
