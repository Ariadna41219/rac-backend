namespace RAC.Application.DTOs;

public record InquilinoDto(
    int      Id,
    string   DNI,
    string   Nombre,
    string   Apellido,
    DateTime FechaNacimiento,
    string?  Telefono,
    string?  Email,
    int      CantidadContratos,
    int      DeudasActivas,
    bool     TieneJuicioActivo
);

public record CreateInquilinoDto(
    string   DNI,
    string   Nombre,
    string   Apellido,
    DateTime FechaNacimiento,
    string?  Telefono,
    string?  Email
);

public record BusquedaInquilinoResultDto(
    InquilinoDto Inquilino,
    int          BusquedasUsadas,
    int          LimiteMensual
);

public record ComentarioPrivadoDto(int Id, string Texto, DateTime Fecha);
public record CreateComentarioDto(string Texto);
public record CreateDeudaDto(decimal Monto, string Origen, string? Descripcion);
public record CreateJuicioDto(string Tipo, DateTime FechaInicio, string? NumeroExpediente, string? Observaciones);
