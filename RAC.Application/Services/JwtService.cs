using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace RAC.Application.Services;

public class JwtService : IJwtService
{
    private readonly IConfiguration _config;

    public JwtService(IConfiguration config) => _config = config;

    public string GenerarToken(
        Usuario usuario, Inmobiliaria? inmobiliaria,
        string planActual, int busquedasRestantes)
    {
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Email,          usuario.Email),
            new(ClaimTypes.Name,           $"{usuario.Nombre} {usuario.Apellido}"),
            new(ClaimTypes.Role,           usuario.Rol.ToString()),
            new("planActual",              planActual),
            new("busquedasRestantes",      busquedasRestantes.ToString())
        };

        if (inmobiliaria != null)
        {
            claims.Add(new("inmobiliariaId",      inmobiliaria.Id.ToString()));
            claims.Add(new("estadoInmobiliaria",  inmobiliaria.Estado.ToString()));
        }

        var key   = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(
                        _config["Jwt:Key"] ?? throw new InvalidOperationException("JWT Key no configurada.")));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer:             _config["Jwt:Issuer"],
            audience:           _config["Jwt:Audience"],
            claims:             claims,
            expires:            DateTime.UtcNow.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public string GenerarRefreshToken()
    {
        var bytes = new byte[64];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(bytes);
        return Convert.ToBase64String(bytes);
    }
}
