namespace RAC.API.Controllers;

[ApiController]
[Route("api/suscripciones")]
public class SuscripcionesController : ControllerBase
{
    private readonly IMercadoPagoService _mp;
    private readonly IAdminService       _admin;

    public SuscripcionesController(IMercadoPagoService mp, IAdminService admin)
    {
        _mp    = mp;
        _admin = admin;
    }

    private int InmobiliariaId => int.Parse(User.FindFirstValue("inmobiliariaId") ?? "0");

    [HttpGet("planes")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPlanes() => Ok(await _admin.ObtenerPlanesAsync());

    /// <summary>Genera preferencia de Mercado Pago para contratar un plan.</summary>
    [HttpPost("checkout")]
    [Authorize]
    public async Task<IActionResult> Checkout([FromBody] SuscripcionCheckoutDto dto)
    {
        try   { return Ok(await _mp.CrearPreferenciaAsync(dto.PlanId, InmobiliariaId)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}
