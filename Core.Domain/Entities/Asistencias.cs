
    public class Asistencias
    {
        public int IdAsistencias { get; set; }

        public DateTime Fecha { get; set; }

        public bool Presentes { get; set; }

        public string? Observacion { get; set; }

        // FK y navegacion
        public int CursoId { get; set; }
        public Cursos Cursos { get; set; }
    }
