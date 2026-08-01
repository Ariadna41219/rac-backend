namespace RAC.Application.Interfaces;

public interface IAdminService
{
    Task<List<InmobiliariaAdminDto>> ObtenerInmobiliariasAsync(string? estado = null);
    Task<InmobiliariaAdminDto>       AprobarRechazarAsync(int id, AprobacionDto dto);
    Task<List<PlanDto>>              ObtenerPlanesAsync();
    Task<PlanDto>                    ActualizarPlanAsync(int id, PlanDto dto);
    Task<DashboardDto>               ObtenerDashboardAsync();
}
