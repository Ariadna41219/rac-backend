namespace RAC.Domain.Entities;

public class Usuario
{
    public int         Id           { get; set; }
    public string      Nombre       { get; set; } = string.Empty;
    public string      Apellido     { get; set; } = string.Empty;
    public string      Email        { get; set; } = string.Empty;
    public string      PasswordHash { get; set; } = string.Empty;
    public RolUsuario  Rol          { get; set; } = RolUsuario.Operador;
    public bool        Activo       { get; set; } = true;
    public DateTime    FechaAlta    { get; set; } = DateTime.UtcNow;

    public int?          InmobiliariaId { get; set; }
    public Inmobiliaria? Inmobiliaria   { get; set; }
}
