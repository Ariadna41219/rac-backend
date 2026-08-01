namespace RAC.Application.DTOs;

public record CreateContratoDto(
    int      InquilinoId,
    DateTime FechaInicio,
    DateTime FechaFin,
    decimal  MontoAlquiler,
    string?  DireccionPropiedad,
    string?  Observaciones
);

public record ContratoDto(
    int      Id,
    int      InquilinoId,
    string   InquilinoNombreCompleto,
    string   InquilinoDNI,
    DateTime FechaInicio,
    DateTime FechaFin,
    DateTime? FechaFinAnticipada,
    decimal  MontoAlquiler,
    bool     AutorizacionCargada,
    bool     Activo,
    List<PagoDto> Pagos
);

public record PagoDto(
    int      Id,
    decimal  Monto,
    DateTime FechaVencimiento,
    DateTime? FechaPago,
    string   Estado
);

public record CreatePagoDto(int ContratoId, decimal Monto, DateTime FechaVencimiento);
public record RegistrarPagoDto(DateTime FechaPago, string? Observaciones);
public record FinalizarAnticipadoDto(DateTime FechaFinAnticipada);
