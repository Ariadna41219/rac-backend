namespace RAC.Domain.Entities;

public class Inquilino
{
    public int      Id              { get; set; }
    public string   DNI             { get; set; } = string.Empty;
    public string   Nombre          { get; set; } = string.Empty;
    public string   Apellido        { get; set; } = string.Empty;
    public DateTime FechaNacimiento { get; set; }
    public string?  Telefono        { get; set; }
    public string?  Email           { get; set; }
    public DateTime FechaRegistro   { get; set; } = DateTime.UtcNow;

    public ICollection<Contrato>          Contratos  { get; set; } = new List<Contrato>();
    public ICollection<Deuda>             Deudas     { get; set; } = new List<Deuda>();
    public ICollection<Juicio>            Juicios    { get; set; } = new List<Juicio>();
    public ICollection<ComentarioPrivado> Comentarios{ get; set; } = new List<ComentarioPrivado>();
}
