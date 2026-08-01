namespace RAC.Application.DTOs;

public record ZonaDto(int Id, string Nombre, string? Descripcion);

public record ForoPostDto(
    int      Id,
    int      ZonaId,
    string   ZonaNombre,
    string   InmobiliariaRazonSocial,
    string   AutorNombre,
    string   Titulo,
    string   Contenido,
    DateTime FechaCreacion,
    int      CantidadComentarios
);

public record CreateForoPostDto(string Titulo, string Contenido);

public record ForoComentarioDto(
    int      Id,
    string   AutorNombre,
    string   InmobiliariaRazonSocial,
    string   Contenido,
    DateTime FechaCreacion
);

public record CreateForoComentarioDto(string Contenido);

public record ChatGrupalMensajeDto(
    int      Id,
    string   InmobiliariaRazonSocial,
    string   AutorNombre,
    string   Contenido,
    DateTime Fecha
);

public record ChatPrivadoMensajeDto(
    int      Id,
    int      InmobiliariaOrigenId,
    string   InmobiliariaOrigenNombre,
    string   Contenido,
    DateTime Fecha,
    bool     Leido
);
