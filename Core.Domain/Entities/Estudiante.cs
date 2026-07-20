using Inscripcion.Domain.Entities;

namespace Core.Domain;

public class Estudiantes
{
    public int IdEstudiante { get; set; }
    public required string Name { get; set; }
    public required string LastName { get; set; }
    public required string Cedula { get; set; }
    public DateTime FechaNacimiento { get; set; }
    public string? Direccion { get; set; }
    public int Telefono { get; set; }
    public string? Email { get; set; }
    public DateTime FechaIngreso { get; set; }
    public bool Activo { get; set; }

    
    


}
