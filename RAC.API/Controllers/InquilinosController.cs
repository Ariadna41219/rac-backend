namespace RAC.API.Controllers;

[ApiController]
[Route("api/inquilinos")]
[Authorize]
public class InquilinosController : ControllerBase
{
    private readonly IInquilinoService _svc;

    public InquilinosController(IInquilinoService svc) => _svc = svc;

    private int InmobiliariaId => int.Parse(User.FindFirstValue("inmobiliariaId") ?? "0");
    private int UsuarioId      => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    /// <summary>Buscar inquilino por DNI. Descuenta una búsqueda del límite mensual.</summary>
    [HttpGet("buscar")]
    public async Task<IActionResult> Buscar([FromQuery] string dni)
    {
        if (string.IsNullOrWhiteSpace(dni)) return BadRequest(new { message = "DNI requerido." });
        try
        {
            var result = await _svc.BuscarPorDniAsync(dni, InmobiliariaId);
            return result == null ? NotFound(new { message = $"No se encontró inquilino con DNI {dni}." }) : Ok(result);
        }
        catch (InvalidOperationException ex) { return StatusCode(429, new { message = ex.Message }); }
    }

    /// <summary>Registrar nuevo inquilino en el sistema.</summary>
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CreateInquilinoDto dto)
    {
        try
        {
            var result = await _svc.CrearAsync(dto, InmobiliariaId);
            return CreatedAtAction(nameof(ObtenerHistorial), new { id = result.Id }, result);
        }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    /// <summary>Historial completo del inquilino (contratos, deudas, juicios).</summary>
    [HttpGet("{id}/historial")]
    public async Task<IActionResult> ObtenerHistorial(int id)
    {
        var result = await _svc.ObtenerHistorialAsync(id, InmobiliariaId);
        return result == null ? NotFound() : Ok(result);
    }

    /// <summary>Comentarios privados — solo visibles para esta inmobiliaria.</summary>
    [HttpGet("{id}/comentarios")]
    public async Task<IActionResult> GetComentarios(int id)
        => Ok(await _svc.ObtenerComentariosAsync(id, InmobiliariaId));

    [HttpPost("{id}/comentarios")]
    public async Task<IActionResult> AgregarComentario(int id, [FromBody] CreateComentarioDto dto)
        => Ok(await _svc.AgregarComentarioAsync(id, dto, InmobiliariaId));

    [HttpPost("{id}/deudas")]
    public async Task<IActionResult> AgregarDeuda(int id, [FromBody] CreateDeudaDto dto)
        => Ok(await _svc.AgregarDeudaAsync(id, dto, InmobiliariaId));

    [HttpPost("{id}/juicios")]
    public async Task<IActionResult> AgregarJuicio(int id, [FromBody] CreateJuicioDto dto)
        => Ok(await _svc.AgregarJuicioAsync(id, dto, InmobiliariaId));
}
