namespace RAC.Application.Interfaces;

public interface IForoService
{
    Task<List<ZonaDto>>         ObtenerZonasAsync();
    Task<List<ForoPostDto>>     ObtenerPostsPorZonaAsync(int zonaId);
    Task<ForoPostDto>           CrearPostAsync(int zonaId, CreateForoPostDto dto, int inmobiliariaId, int autorId);
    Task<List<ForoComentarioDto>> ObtenerComentariosAsync(int postId);
    Task<ForoComentarioDto>     CrearComentarioAsync(int postId, CreateForoComentarioDto dto, int inmobiliariaId, int autorId);
}
