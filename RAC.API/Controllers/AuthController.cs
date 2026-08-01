namespace RAC.API.Controllers;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth) => _auth = auth;

    /// <summary>Registro de nueva inmobiliaria (queda en estado Pendiente hasta aprobación manual).</summary>
    [HttpPost("registro")]
    public async Task<IActionResult> Registrar([FromBody] RegistroInmobiliariaDto dto)
    {
        try   { return Ok(await _auth.RegistrarInmobiliariaAsync(dto)); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    /// <summary>Login — devuelve JWT con claims de plan, rol e inmobiliaria.</summary>
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto dto)
    {
        try   { return Ok(await _auth.LoginAsync(dto)); }
        catch (UnauthorizedAccessException ex) { return Unauthorized(new { message = ex.Message }); }
    }
}
