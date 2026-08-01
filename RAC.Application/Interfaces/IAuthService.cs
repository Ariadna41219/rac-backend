namespace RAC.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> RegistrarInmobiliariaAsync(RegistroInmobiliariaDto dto);
    Task<AuthResponseDto> LoginAsync(LoginDto dto);
}
