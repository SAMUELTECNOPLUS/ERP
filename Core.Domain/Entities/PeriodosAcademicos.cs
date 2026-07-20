
using Inscripcion.Domain.Entities;

public class PeriodoAcademicos
    {
        public int IdPeriodo { get; set; }

        public required string Nombre { get; set; }

        public DateTime FechaInicio { get; set; }

        public DateTime FechaFin { get; set; }

        public bool Activo { get; set; }

        // Navegación
        public ICollection<Cursos> Cursos { get; set; } = new List<Cursos>(); //
        public ICollection<Calificaciones> Calificaciones { get; set; } = new List<Calificaciones>();//
    }
