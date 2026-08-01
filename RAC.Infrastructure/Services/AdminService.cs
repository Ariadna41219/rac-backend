namespace RAC.Infrastructure.Services;

public class AdminService : IAdminService
{
    private readonly AppDbContext _db;

    public AdminService(AppDbContext db) => _db = db;

    public async Task<List<InmobiliariaAdminDto>> ObtenerInmobiliariasAsync(string? estado)
    {
        var query = _db.Inmobiliarias.AsQueryable();

        if (!string.IsNullOrEmpty(estado) && Enum.TryParse<EstadoInmobiliaria>(estado, out var est))
            query = query.Where(i => i.Estado == est);

        var inmobiliarias = await query.OrderByDescending(i => i.FechaAlta).ToListAsync();

        var inicioMes = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
        var result    = new List<InmobiliariaAdminDto>();

        foreach (var inm in inmobiliarias)
        {
            var suscripcion = await _db.Suscripciones
                .Include(s => s.Plan)
                .Where(s => s.InmobiliariaId == inm.Id && s.Estado == EstadoSuscripcion.Activa)
                .FirstOrDefaultAsync();

            var busquedas = await _db.BusquedaLogs
                .CountAsync(b => b.InmobiliariaId == inm.Id && b.Fecha >= inicioMes);

            result.Add(new InmobiliariaAdminDto(
                inm.Id, inm.RazonSocial, inm.CUIT, inm.Email, inm.Telefono,
                inm.Estado.ToString(), inm.FechaAlta, inm.FechaAprobacion,
                suscripcion?.Plan.Nombre ?? "Free", busquedas
            ));
        }
        return result;
    }

    public async Task<InmobiliariaAdminDto> AprobarRechazarAsync(int id, AprobacionDto dto)
    {
        var inm = await _db.Inmobiliarias.FindAsync(id)
            ?? throw new KeyNotFoundException("Inmobiliaria no encontrada.");

        inm.Estado          = dto.Aprobar ? EstadoInmobiliaria.Aprobada : EstadoInmobiliaria.Rechazada;
        inm.FechaAprobacion = dto.Aprobar ? DateTime.UtcNow : null;
        await _db.SaveChangesAsync();

        var suscripcion = await _db.Suscripciones
            .Include(s => s.Plan)
            .Where(s => s.InmobiliariaId == id && s.Estado == EstadoSuscripcion.Activa)
            .FirstOrDefaultAsync();

        return new InmobiliariaAdminDto(
            inm.Id, inm.RazonSocial, inm.CUIT, inm.Email, inm.Telefono,
            inm.Estado.ToString(), inm.FechaAlta, inm.FechaAprobacion,
            suscripcion?.Plan.Nombre ?? "Free", 0
        );
    }

    public async Task<List<PlanDto>> ObtenerPlanesAsync() =>
        await _db.Planes
            .Select(p => new PlanDto(p.Id, p.Nombre, p.LimiteBusquedasMensuales,
                p.NotificacionesWhatsApp, p.ChatPrivado, p.ForosHabilitados, p.PrecioMensual))
            .ToListAsync();

    public async Task<PlanDto> ActualizarPlanAsync(int id, PlanDto dto)
    {
        var plan = await _db.Planes.FindAsync(id)
            ?? throw new KeyNotFoundException("Plan no encontrado.");

        plan.LimiteBusquedasMensuales = dto.LimiteBusquedasMensuales;
        plan.PrecioMensual            = dto.PrecioMensual;
        plan.NotificacionesWhatsApp   = dto.NotificacionesWhatsApp;
        plan.ChatPrivado              = dto.ChatPrivado;
        plan.ForosHabilitados         = dto.ForosHabilitados;
        await _db.SaveChangesAsync();

        return dto with { Id = id };
    }

    public async Task<DashboardDto> ObtenerDashboardAsync()
    {
        var totalInm     = await _db.Inmobiliarias.CountAsync();
        var pendientes   = await _db.Inmobiliarias.CountAsync(i => i.Estado == EstadoInmobiliaria.Pendiente);
        var totalInq     = await _db.Inquilinos.CountAsync();
        var totalContr   = await _db.Contratos.CountAsync();
        var contratosAct = await _db.Contratos.CountAsync(c => c.Activo);
        return new DashboardDto(totalInm, pendientes, totalInq, totalContr, contratosAct);
    }
}
