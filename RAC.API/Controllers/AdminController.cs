namespace RAC.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "SuperAdmin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _admin;

    public AdminController(IAdminService admin) => _admin = admin;

    [HttpGet("dashboard")]
    public async Task<IActionResult> Dashboard() => Ok(await _admin.ObtenerDashboardAsync());

    [HttpGet("inmobiliarias")]
    public async Task<IActionResult> GetInmobiliarias([FromQuery] string? estado)
        => Ok(await _admin.ObtenerInmobiliariasAsync(estado));

    [HttpPut("inmobiliarias/{id}/aprobacion")]
    public async Task<IActionResult> Aprobar(int id, [FromBody] AprobacionDto dto)
    {
        try   { return Ok(await _admin.AprobarRechazarAsync(id, dto)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpGet("planes")]
    public async Task<IActionResult> GetPlanes() => Ok(await _admin.ObtenerPlanesAsync());

    [HttpPut("planes/{id}")]
    public async Task<IActionResult> ActualizarPlan(int id, [FromBody] PlanDto dto)
    {
        try   { return Ok(await _admin.ActualizarPlanAsync(id, dto)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}
