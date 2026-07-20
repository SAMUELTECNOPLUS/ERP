public class Empleados
{
    public int Id { get; set; }
    public required string Nombres { get; set; }
    public required string Apellidos { get; set; }
    public required string Cedula { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string Cargo { get; set; } = string.Empty;
    public DateTime FechaContratacion { get; set; }
    public decimal Salario { get; set; }
    public bool Activo { get; set; } = true;

    // Relación con Departamento (¡Ajuste clave aquí!)
    public int DepartamentoId { get; set; }
    public Departamentos Departamento { get; set; }
}