using Inscripcion.Domain.Entities;

namespace Core.Domain;

public class Roles
{
    public int IdRol { get; set; }

    public required string Nombre { get; set; }

    public string? Descripcion { get; set; }

    public bool Activo { get; set; } = true;

    // Auditoría
    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    // Navegación
    public ICollection<Usuarios> Usuarios { get; set; } = new List<Usuarios>();//
}
