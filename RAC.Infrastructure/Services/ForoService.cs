namespace RAC.Infrastructure.Services;

public class ForoService : IForoService
{
    private readonly AppDbContext _db;

    public ForoService(AppDbContext db) => _db = db;

    public async Task<List<ZonaDto>> ObtenerZonasAsync() =>
        await _db.Zonas.Where(z => z.Activa)
            .Select(z => new ZonaDto(z.Id, z.Nombre, z.Descripcion))
            .ToListAsync();

    public async Task<List<ForoPostDto>> ObtenerPostsPorZonaAsync(int zonaId) =>
        await _db.ForoPosts
            .Include(p => p.Zona)
            .Include(p => p.Inmobiliaria)
            .Include(p => p.Autor)
            .Include(p => p.Comentarios)
            .Where(p => p.ZonaId == zonaId && p.Activo)
            .OrderByDescending(p => p.FechaCreacion)
            .Select(p => new ForoPostDto(
                p.Id, p.ZonaId, p.Zona.Nombre, p.Inmobiliaria.RazonSocial,
                $"{p.Autor.Nombre} {p.Autor.Apellido}",
                p.Titulo, p.Contenido, p.FechaCreacion, p.Comentarios.Count
            )).ToListAsync();

    public async Task<ForoPostDto> CrearPostAsync(
        int zonaId, CreateForoPostDto dto, int inmobiliariaId, int autorId)
    {
        // Verificar que el plan permite foros
        var suscripcion = await _db.Suscripciones
            .Include(s => s.Plan)
            .FirstOrDefaultAsync(s => s.InmobiliariaId == inmobiliariaId && s.Estado == EstadoSuscripcion.Activa);

        if (suscripcion?.Plan.ForosHabilitados == false)
            throw new InvalidOperationException("Tu plan no incluye acceso a los foros. Actualizá a Pro o superior.");

        var zona         = await _db.Zonas.FindAsync(zonaId)         ?? throw new KeyNotFoundException("Zona no encontrada.");
        var autor        = await _db.Usuarios.FindAsync(autorId)      ?? throw new KeyNotFoundException("Usuario no encontrado.");
        var inmobiliaria = await _db.Inmobiliarias.FindAsync(inmobiliariaId) ?? throw new KeyNotFoundException("Inmobiliaria no encontrada.");

        var post = new ForoPost
        {
            ZonaId         = zonaId,
            InmobiliariaId = inmobiliariaId,
            AutorId        = autorId,
            Titulo         = dto.Titulo,
            Contenido      = dto.Contenido
        };
        _db.ForoPosts.Add(post);
        await _db.SaveChangesAsync();

        return new ForoPostDto(post.Id, zonaId, zona.Nombre, inmobiliaria.RazonSocial,
            $"{autor.Nombre} {autor.Apellido}", post.Titulo, post.Contenido, post.FechaCreacion, 0);
    }

    public async Task<List<ForoComentarioDto>> ObtenerComentariosAsync(int postId) =>
        await _db.ForoComentarios
            .Include(c => c.Autor)
            .Where(c => c.ForoPostId == postId)
            .OrderBy(c => c.FechaCreacion)
            .Select(c => new ForoComentarioDto(
                c.Id, $"{c.Autor.Nombre} {c.Autor.Apellido}", "", c.Contenido, c.FechaCreacion
            )).ToListAsync();

    public async Task<ForoComentarioDto> CrearComentarioAsync(
        int postId, CreateForoComentarioDto dto, int inmobiliariaId, int autorId)
    {
        var autor = await _db.Usuarios.FindAsync(autorId)
            ?? throw new KeyNotFoundException("Usuario no encontrado.");

        var comentario = new ForoComentario
        {
            ForoPostId     = postId,
            AutorId        = autorId,
            InmobiliariaId = inmobiliariaId,
            Contenido      = dto.Contenido
        };
        _db.ForoComentarios.Add(comentario);
        await _db.SaveChangesAsync();

        return new ForoComentarioDto(comentario.Id,
            $"{autor.Nombre} {autor.Apellido}", "", comentario.Contenido, comentario.FechaCreacion);
    }
}
