namespace RAC.Application.DTOs;

public record PlanDto(
    int     Id,
    string  Nombre,
    int     LimiteBusquedasMensuales,
    bool    NotificacionesWhatsApp,
    bool    ChatPrivado,
    bool    ForosHabilitados,
    decimal PrecioMensual
);

public record SuscripcionCheckoutDto(int PlanId);
public record SuscripcionCheckoutResponseDto(string InitPoint, string PreferenceId);
