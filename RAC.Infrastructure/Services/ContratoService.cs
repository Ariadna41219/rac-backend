namespace RAC.Infrastructure.Services;

public class ContratoService : IContratoService
{
    private readonly AppDbContext _db;

    public ContratoService(AppDbContext db) => _db = db;

    public async Task<ContratoDto> CrearAsync(CreateContratoDto dto, int inmobiliariaId)
    {
        var inquilino = await _db.Inquilinos.FindAsync(dto.InquilinoId)
            ?? throw new KeyNotFoundException("Inquilino no encontrado.");

        var contrato = new Contrato
        {
            InquilinoId        = dto.InquilinoId,
            InmobiliariaId     = inmobiliariaId,
            FechaInicio        = dto.FechaInicio,
            FechaFin           = dto.FechaFin,
            MontoAlquiler      = dto.MontoAlquiler,
            DireccionPropiedad = dto.DireccionPropiedad,
            Observaciones      = dto.Observaciones,
            Activo             = false // Se activa al subir la autorización
        };
        _db.Contratos.Add(contrato);
        await _db.SaveChangesAsync();
        return MapDto(contrato, inquilino);
    }

    public async Task SubirAutorizacionAsync(int contratoId, int inmobiliariaId, string fileUrl)
    {
        var c = await _db.Contratos
            .FirstOrDefaultAsync(x => x.Id == contratoId && x.InmobiliariaId == inmobiliariaId)
            ?? throw new KeyNotFoundException("Contrato no encontrado.");

        c.ArchivoAutorizacionUrl = fileUrl;
        c.Activo = true; // Activar contrato al tener autorización
        await _db.SaveChangesAsync();
    }

    public async Task FinalizarAnticipadoAsync(int contratoId, int inmobiliariaId, DateTime fechaFin)
    {
        var c = await _db.Contratos
            .FirstOrDefaultAsync(x => x.Id == contratoId && x.InmobiliariaId == inmobiliariaId)
            ?? throw new KeyNotFoundException("Contrato no encontrado.");

        c.FechaFinAnticipada = fechaFin;
        c.Activo             = false;
        await _db.SaveChangesAsync();
    }

    public async Task<List<ContratoDto>> ObtenerPorInmobiliariaAsync(int inmobiliariaId)
    {
        var contratos = await _db.Contratos
            .Include(c => c.Inquilino)
            .Include(c => c.Pagos)
            .Where(c => c.InmobiliariaId == inmobiliariaId)
            .OrderByDescending(c => c.FechaRegistro)
            .ToListAsync();

        return contratos.Select(c => MapDto(c, c.Inquilino)).ToList();
    }

    public async Task<PagoDto> RegistrarPagoAsync(int pagoId, RegistrarPagoDto dto, int inmobiliariaId)
    {
        var pago = await _db.Pagos
            .Include(p => p.Contrato)
            .FirstOrDefaultAsync(p => p.Id == pagoId && p.Contrato.InmobiliariaId == inmobiliariaId)
            ?? throw new KeyNotFoundException("Pago no encontrado.");

        pago.FechaPago     = dto.FechaPago;
        pago.Estado        = EstadoPago.Pagado;
        pago.Observaciones = dto.Observaciones;
        await _db.SaveChangesAsync();
        return MapPagoDto(pago);
    }

    public async Task<PagoDto> CrearPagoAsync(CreatePagoDto dto, int inmobiliariaId)
    {
        _ = await _db.Contratos
            .FirstOrDefaultAsync(c => c.Id == dto.ContratoId && c.InmobiliariaId == inmobiliariaId)
            ?? throw new KeyNotFoundException("Contrato no encontrado.");

        var pago = new Pago
        {
            ContratoId       = dto.ContratoId,
            Monto            = dto.Monto,
            FechaVencimiento = dto.FechaVencimiento,
            Estado           = EstadoPago.Pendiente
        };
        _db.Pagos.Add(pago);
        await _db.SaveChangesAsync();
        return MapPagoDto(pago);
    }

    private static ContratoDto MapDto(Contrato c, Inquilino i) => new(
        c.Id, c.InquilinoId, $"{i.Nombre} {i.Apellido}", i.DNI,
        c.FechaInicio, c.FechaFin, c.FechaFinAnticipada, c.MontoAlquiler,
        !string.IsNullOrEmpty(c.ArchivoAutorizacionUrl), c.Activo,
        c.Pagos?.Select(MapPagoDto).ToList() ?? new List<PagoDto>()
    );

    private static PagoDto MapPagoDto(Pago p) =>
        new(p.Id, p.Monto, p.FechaVencimiento, p.FechaPago, p.Estado.ToString());
}
