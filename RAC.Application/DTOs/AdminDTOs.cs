namespace RAC.Application.DTOs;

public record InmobiliariaAdminDto(
    int       Id,
    string    RazonSocial,
    string    CUIT,
    string    Email,
    string    Telefono,
    string    Estado,
    DateTime  FechaAlta,
    DateTime? FechaAprobacion,
    string    PlanActual,
    int       TotalBusquedasEsteMes
);

public record AprobacionDto(bool Aprobar, string? MotivoRechazo);

public record DashboardDto(
    int TotalInmobiliarias,
    int InmobiliariasPendientes,
    int TotalInquilinos,
    int TotalContratos,
    int ContratosActivos
);
