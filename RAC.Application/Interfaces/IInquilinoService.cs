namespace RAC.Application.Interfaces;

public interface IInquilinoService
{
    Task<BusquedaInquilinoResultDto?> BuscarPorDniAsync(string dni, int inmobiliariaId);
    Task<InquilinoDto>                CrearAsync(CreateInquilinoDto dto, int inmobiliariaId);
    Task<InquilinoDto?>               ObtenerHistorialAsync(int inquilinoId, int inmobiliariaId);
    Task<ComentarioPrivadoDto>        AgregarComentarioAsync(int inquilinoId, CreateComentarioDto dto, int inmobiliariaId);
    Task<List<ComentarioPrivadoDto>>  ObtenerComentariosAsync(int inquilinoId, int inmobiliariaId);
    Task<Deuda>                       AgregarDeudaAsync(int inquilinoId, CreateDeudaDto dto, int inmobiliariaId);
    Task<Juicio>                      AgregarJuicioAsync(int inquilinoId, CreateJuicioDto dto, int inmobiliariaId);
}
