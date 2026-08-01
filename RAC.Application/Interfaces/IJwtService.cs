namespace RAC.Application.Interfaces;

public interface IJwtService
{
    string GenerarToken(Usuario usuario, Inmobiliaria? inmobiliaria, string planActual, int busquedasRestantes);
    string GenerarRefreshToken();
}
