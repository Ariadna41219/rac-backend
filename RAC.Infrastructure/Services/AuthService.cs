using RAC.Application.Services;

namespace RAC.Infrastructure.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IJwtService  _jwt;
    private readonly IEmailService _email;
    public AuthService( AppDbContext db,IJwtService jwt,IEmailService email)
    {
        _db = db;
        _jwt = jwt;
        _email = email;
    }

    public async Task<AuthResponseDto> RegistrarInmobiliariaAsync(RegistroInmobiliariaDto dto)
    {
        if (await _db.Usuarios.AnyAsync(u => u.Email == dto.Email))
            throw new InvalidOperationException("El email ya está registrado.");

        if (await _db.Inmobiliarias.AnyAsync(i => i.CUIT == dto.CUIT))
            throw new InvalidOperationException("El CUIT ya está registrado.");

        var planFree = await _db.Planes.FirstAsync(p => p.Nombre == "Free");

        var inmobiliaria = new Inmobiliaria
        {
            RazonSocial = dto.RazonSocial,
            CUIT        = dto.CUIT,
            Email       = dto.Email,
            Telefono    = dto.Telefono,
            Direccion   = dto.Direccion,
            Estado      = EstadoInmobiliaria.Pendiente
        };
        _db.Inmobiliarias.Add(inmobiliaria);
        await _db.SaveChangesAsync();

        _db.Suscripciones.Add(new Suscripcion
        {
            InmobiliariaId  = inmobiliaria.Id,
            PlanId          = planFree.Id,
            FechaInicio     = DateTime.UtcNow,
            FechaVencimiento = DateTime.UtcNow.AddYears(100),
            Estado          = EstadoSuscripcion.Activa
        });

        var admin = new Usuario
        {
            Nombre       = dto.NombreAdmin,
            Apellido     = dto.ApellidoAdmin,
            Email        = dto.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            Rol          = RolUsuario.AdminInmobiliaria,
            InmobiliariaId = inmobiliaria.Id
        };
        _db.Usuarios.Add(admin);
        await _db.SaveChangesAsync();
        await _email.NotificarNuevoRegistroAsync(
    inmobiliaria.RazonSocial,
    inmobiliaria.CUIT,
    inmobiliaria.Email,
    inmobiliaria.Telefono
);
        var token = _jwt.GenerarToken(admin, inmobiliaria, planFree.Nombre, planFree.LimiteBusquedasMensuales);
        return new AuthResponseDto(token, _jwt.GenerarRefreshToken(),
            admin.Email, $"{admin.Nombre} {admin.Apellido}",
            admin.Rol.ToString(), inmobiliaria.Id,
            inmobiliaria.Estado.ToString(), planFree.Nombre,
            planFree.LimiteBusquedasMensuales);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto)
    {
        var usuario = await _db.Usuarios
            .Include(u => u.Inmobiliaria)
            .FirstOrDefaultAsync(u => u.Email == dto.Email && u.Activo)
            ?? throw new UnauthorizedAccessException("Credenciales inválidas.");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, usuario.PasswordHash))
            throw new UnauthorizedAccessException("Credenciales inválidas.");

        if (usuario.Inmobiliaria?.Estado == EstadoInmobiliaria.Pendiente)
            throw new UnauthorizedAccessException("Tu inmobiliaria está pendiente de aprobación.");

        if (usuario.Inmobiliaria?.Estado == EstadoInmobiliaria.Rechazada)
            throw new UnauthorizedAccessException("Tu inmobiliaria fue rechazada. Contactate con soporte.");

        // Plan activo
        string planActual     = "Free";
        int    limiteBusquedas = 10;

        if (usuario.InmobiliariaId.HasValue)
        {
            var suscripcion = await _db.Suscripciones
                .Include(s => s.Plan)
                .Where(s => s.InmobiliariaId == usuario.InmobiliariaId && s.Estado == EstadoSuscripcion.Activa)
                .FirstOrDefaultAsync();

            if (suscripcion != null)
            {
                planActual      = suscripcion.Plan.Nombre;
                limiteBusquedas = suscripcion.Plan.LimiteBusquedasMensuales;
            }
        }

        // Búsquedas usadas este mes
        int busquedasUsadas = 0;
        if (usuario.InmobiliariaId.HasValue)
        {
            var inicioMes = new DateTime(DateTime.UtcNow.Year, DateTime.UtcNow.Month, 1);
            busquedasUsadas = await _db.BusquedaLogs
                .CountAsync(b => b.InmobiliariaId == usuario.InmobiliariaId && b.Fecha >= inicioMes);
        }

        var restantes = limiteBusquedas == -1
            ? int.MaxValue
            : Math.Max(0, limiteBusquedas - busquedasUsadas);

        var token = _jwt.GenerarToken(usuario, usuario.Inmobiliaria, planActual, restantes);
        return new AuthResponseDto(token, _jwt.GenerarRefreshToken(),
            usuario.Email, $"{usuario.Nombre} {usuario.Apellido}",
            usuario.Rol.ToString(), usuario.InmobiliariaId,
            usuario.Inmobiliaria?.Estado.ToString() ?? "",
            planActual, restantes);
    }
}
