using Core.Domain;

public class AsistenciaDetalles
{
    public int IdAsistenciaDetallada { get; set; }

    public int AsistenciaId { get; set; }
    public Asistencias Asistencia { get; set; }

    public bool Presente { get; set; } // True = Presente, False = Ausente
    public string? Observacion { get; set; } // Ej: "Llegó tarde" o "Justificado
                                             // 

    //FK y navegacion
    public int IdMatricula { get; set; }
    public Matricula matricula { get; set; }

}