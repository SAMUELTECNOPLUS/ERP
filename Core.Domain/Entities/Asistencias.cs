
    public class Asistencias
    {
    public int IdAsistencias { get; set; }
    public DateOnly Fecha { get; set; }
    public bool Asistio { get; set; }
    public string? Observacion { get; set; }

    // FK y navegacion
    public int CursoId { get; set; }
    public Cursos Cursos { get; set; }
}
