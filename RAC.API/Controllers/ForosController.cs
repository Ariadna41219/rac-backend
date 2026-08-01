namespace RAC.API.Controllers;

[ApiController]
[Route("api/zonas")]
[Authorize]
public class ForosController : ControllerBase
{
    private readonly IForoService _svc;

    public ForosController(IForoService svc) => _svc = svc;

    private int InmobiliariaId => int.Parse(User.FindFirstValue("inmobiliariaId") ?? "0");
    private int UsuarioId      => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetZonas() => Ok(await _svc.ObtenerZonasAsync());

    [HttpGet("{zonaId}/foro")]
    public async Task<IActionResult> GetPosts(int zonaId)
        => Ok(await _svc.ObtenerPostsPorZonaAsync(zonaId));

    [HttpPost("{zonaId}/foro")]
    public async Task<IActionResult> CrearPost(int zonaId, [FromBody] CreateForoPostDto dto)
    {
        try   { return Ok(await _svc.CrearPostAsync(zonaId, dto, InmobiliariaId, UsuarioId)); }
        catch (InvalidOperationException ex) { return StatusCode(403, new { message = ex.Message }); }
        catch (KeyNotFoundException ex)      { return NotFound(new { message = ex.Message }); }
    }

    [HttpGet("foro/{postId}/comentarios")]
    public async Task<IActionResult> GetComentarios(int postId)
        => Ok(await _svc.ObtenerComentariosAsync(postId));

    [HttpPost("foro/{postId}/comentarios")]
    public async Task<IActionResult> CrearComentario(int postId, [FromBody] CreateForoComentarioDto dto)
    {
        try   { return Ok(await _svc.CrearComentarioAsync(postId, dto, InmobiliariaId, UsuarioId)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}
