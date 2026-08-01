namespace RAC.Infrastructure.Services;

public class InquilinoService : IInquilinoService
{
    private readonly AppDbContext    _db;
    private readonly IWhatsAppService _wa;

    public InquilinoService(AppDbContext db, IWhatsAppService wa)
    {
        _db = db;
        _wa = wa;
    }

    public async Task<BusquedaInquilinoResultDto?> BuscarPorDniAsync(string dni, int inmobiliariaId)
    {
        // Verificar límite mensual
        var suscripcion = await _db.Suscripciones
            .Include(s => s.Plan)
            .Where(s => s.InmobiliariaId == inmobiliariaId && s.Estado == EstadoSuscripcion.Activa)
            .FirstOrDefaultAsync();

        var limite    = suscripcion?.Plan.LimiteBusquedasMensuales ?? 10;
        var inicioMes = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var usadas    = await _db.BusquedaLogs
            .CountAsync(b => b.InmobiliariaId == inmobiliariaId && b.Fecha >= inicioMes);

        if (limite != -1 && usadas >= limite)
            throw new InvalidOperationException(
                $"Límite mensual de {limite} búsquedas alcanzado. Actualizá tu plan.");

        // Registrar búsqueda
        _db.BusquedaLogs.Add(new BusquedaLog
        {
            InmobiliariaId = inmobiliariaId,
            DNIBuscado     = dni,
            Fecha          = DateTime.UtcNow
        });
        await _db.SaveChangesAsync();

        var inquilino = await _db.Inquilinos
            .Include(i => i.Contratos)
            .Include(i => i.Deudas)
            .Include(i => i.Juicios)
            .FirstOrDefaultAsync(i => i.DNI == dni);

        if (inquilino == null) return null;

        // Notificar por WhatsApp si plan Premium
        if (suscripcion?.Plan.NotificacionesWhatsApp == true)
        {
            var inm = await _db.Inmobiliarias.FindAsync(inmobiliariaId);
            if (inm?.Telefono != null)
                await _wa.NotificarBusquedaAsync(inm.Telefono, dni, inm.RazonSocial);
        }

        return new BusquedaInquilinoResultDto(MapDto(inquilino), usadas + 1, limite);
    }

    public async Task<InquilinoDto> CrearAsync(CreateInquilinoDto dto, int inmobiliariaId)
    {
        if (await _db.Inquilinos.AnyAsync(i => i.DNI == dto.DNI))
            throw new InvalidOperationException($"Ya existe un inquilino con DNI {dto.DNI}.");

        var inquilino = new Inquilino
        {
            DNI             = dto.DNI,
            Nombre          = dto.Nombre,
            Apellido        = dto.Apellido,
            FechaNacimiento = dto.FechaNacimiento,
            Telefono        = dto.Telefono,
            Email           = dto.Email
        };
        _db.Inquilinos.Add(inquilino);
        await _db.SaveChangesAsync();
        return MapDto(inquilino);
    }

    public async Task<InquilinoDto?> ObtenerHistorialAsync(int inquilinoId, int inmobiliariaId)
    {
        var i = await _db.Inquilinos
            .Include(x => x.Contratos)
            .Include(x => x.Deudas)
            .Include(x => x.Juicios)
            .FirstOrDefaultAsync(x => x.Id == inquilinoId);
        return i == null ? null : MapDto(i);
    }

    public async Task<ComentarioPrivadoDto> AgregarComentarioAsync(
        int inquilinoId, CreateComentarioDto dto, int inmobiliariaId)
    {
        var c = new ComentarioPrivado
        {
            InquilinoId    = inquilinoId,
            InmobiliariaId = inmobiliariaId,
            Texto          = dto.Texto,
            Fecha          = DateTime.UtcNow
        };
        _db.ComentariosPrivados.Add(c);
        await _db.SaveChangesAsync();
        return new ComentarioPrivadoDto(c.Id, c.Texto, c.Fecha);
    }

    public async Task<List<ComentarioPrivadoDto>> ObtenerComentariosAsync(int inquilinoId, int inmobiliariaId)
        => await _db.ComentariosPrivados
            .Where(c => c.InquilinoId == inquilinoId && c.InmobiliariaId == inmobiliariaId)
            .OrderByDescending(c => c.Fecha)
            .Select(c => new ComentarioPrivadoDto(c.Id, c.Texto, c.Fecha))
            .ToListAsync();

    public async Task<Deuda> AgregarDeudaAsync(int inquilinoId, CreateDeudaDto dto, int inmobiliariaId)
    {
        var d = new Deuda
        {
            InquilinoId    = inquilinoId,
            InmobiliariaId = inmobiliariaId,
            Monto          = dto.Monto,
            Origen         = dto.Origen,
            Descripcion    = dto.Descripcion
        };
        _db.Deudas.Add(d);
        await _db.SaveChangesAsync();
        return d;
    }

    public async Task<Juicio> AgregarJuicioAsync(int inquilinoId, CreateJuicioDto dto, int inmobiliariaId)
    {
        var j = new Juicio
        {
            InquilinoId      = inquilinoId,
            InmobiliariaId   = inmobiliariaId,
            Tipo             = dto.Tipo,
            FechaInicio      = dto.FechaInicio,
            NumeroExpediente = dto.NumeroExpediente,
            Observaciones    = dto.Observaciones
        };
        _db.Juicios.Add(j);
        await _db.SaveChangesAsync();
        return j;
    }

    private static InquilinoDto MapDto(Inquilino i) => new(
        i.Id, i.DNI, i.Nombre, i.Apellido, i.FechaNacimiento,
        i.Telefono, i.Email,
        i.Contratos.Count,
        i.Deudas.Count(d => !d.Cancelada),
        i.Juicios.Any(j => j.Estado == EstadoJuicio.Activo)
    );
}
