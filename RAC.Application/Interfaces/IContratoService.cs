namespace RAC.Application.Interfaces;

public interface IContratoService
{
    Task<ContratoDto>       CrearAsync(CreateContratoDto dto, int inmobiliariaId);
    Task                    SubirAutorizacionAsync(int contratoId, int inmobiliariaId, string fileUrl);
    Task                    FinalizarAnticipadoAsync(int contratoId, int inmobiliariaId, DateTime fechaFin);
    Task<List<ContratoDto>> ObtenerPorInmobiliariaAsync(int inmobiliariaId);
    Task<PagoDto>           RegistrarPagoAsync(int pagoId, RegistrarPagoDto dto, int inmobiliariaId);
    Task<PagoDto>           CrearPagoAsync(CreatePagoDto dto, int inmobiliariaId);
}
