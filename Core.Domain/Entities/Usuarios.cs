using Core.Domain;

public class Usuarios
{
    public int IdUsuario { get; set; }

    public required string NombreUsuario { get; set; }

    public required string Email { get; set; }

    public required string PasswordHash { get; set; }

    public bool Activo { get; set; } = true;

    public DateTime FechaCreacion { get; set; } = DateTime.UtcNow;

    public DateTime? UltimoAcceso { get; set; }

    // Para auditoría
    public DateTime? FechaActualizacion { get; set; }

    // Recuperación de contraseña (opcional)
    public string? TokenRecuperacion { get; set; }

    public DateTime? ExpiraTokenRecuperacion { get; set; }

    // Relación con Rol
    public int RolId { get; set; }

    public Roles Rol { get; set; }
}