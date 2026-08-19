using Core.Domain;

public class AsistenciaDetalles
{
    public int IdAsistenciaDetallada { get; set; }
    public bool Presente { get; set; } // True = Presente, False = Ausente
    public string? Observacion { get; set; } // Ej: "Llegó tarde", "Justificado"

    // FK y navegacion
    public int AsistenciaId { get; set; }
    public Asistencias Asistencia { get; set; }

    public int MatriculaId { get; set; }
    public Matricula Matricula { get; set; }

}