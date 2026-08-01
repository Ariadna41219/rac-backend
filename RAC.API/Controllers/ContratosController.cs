namespace RAC.API.Controllers;

[ApiController]
[Route("api/contratos")]
[Authorize]
public class ContratosController : ControllerBase
{
    private readonly IContratoService _svc;

    public ContratosController(IContratoService svc) => _svc = svc;

    private int InmobiliariaId => int.Parse(User.FindFirstValue("inmobiliariaId") ?? "0");

    [HttpGet]
    public async Task<IActionResult> GetMisContratos()
        => Ok(await _svc.ObtenerPorInmobiliariaAsync(InmobiliariaId));

    /// <summary>Crea contrato. Queda inactivo hasta subir autorización firmada.</summary>
    [HttpPost]
    public async Task<IActionResult> Crear([FromBody] CreateContratoDto dto)
    {
        try   { return Ok(await _svc.CrearAsync(dto, InmobiliariaId)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    /// <summary>Subir autorización firmada obligatoria (activa el contrato).</summary>
    [HttpPost("{id}/autorizacion")]
    public async Task<IActionResult> SubirAutorizacion(int id, IFormFile archivo)
    {
        if (archivo == null || archivo.Length == 0)
            return BadRequest(new { message = "El archivo de autorización es obligatorio." });

        var ext      = Path.GetExtension(archivo.FileName);
        var fileName = $"auth_{id}_{Guid.NewGuid()}{ext}";
        var dir      = Path.Combine("uploads", "autorizaciones");
        Directory.CreateDirectory(dir);
        var fullPath = Path.Combine(dir, fileName);

        await using (var stream = System.IO.File.Create(fullPath))
            await archivo.CopyToAsync(stream);

        try
        {
            await _svc.SubirAutorizacionAsync(id, InmobiliariaId, fullPath);
            return Ok(new { url = fullPath, message = "Autorización cargada. Contrato activado." });
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpPut("{id}/finalizar-anticipado")]
    public async Task<IActionResult> FinalizarAnticipado(int id, [FromBody] FinalizarAnticipadoDto dto)
    {
        try
        {
            await _svc.FinalizarAnticipadoAsync(id, InmobiliariaId, dto.FechaFinAnticipada);
            return NoContent();
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpPost("pagos")]
    public async Task<IActionResult> CrearPago([FromBody] CreatePagoDto dto)
    {
        try   { return Ok(await _svc.CrearPagoAsync(dto, InmobiliariaId)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpPut("pagos/{pagoId}/registrar")]
    public async Task<IActionResult> RegistrarPago(int pagoId, [FromBody] RegistrarPagoDto dto)
    {
        try   { return Ok(await _svc.RegistrarPagoAsync(pagoId, dto, InmobiliariaId)); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}
