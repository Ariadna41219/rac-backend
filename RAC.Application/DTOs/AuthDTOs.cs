namespace RAC.Application.DTOs;

public record RegistroInmobiliariaDto(
    string RazonSocial,
    string CUIT,
    string Email,
    string Telefono,
    string Direccion,
    string NombreAdmin,
    string ApellidoAdmin,
    string Password
);

public record LoginDto(string Email, string Password);

public record AuthResponseDto(
    string  Token,
    string  RefreshToken,
    string  Email,
    string  Nombre,
    string  Rol,
    int?    InmobiliariaId,
    string  EstadoInmobiliaria,
    string  PlanActual,
    int     BusquedasRestantesEsteMes
);
