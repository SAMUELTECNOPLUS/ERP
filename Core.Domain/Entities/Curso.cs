using Inscripcion.Domain.Entities;

public class Cursos
{
    public int IdCurso { get; set; }
    public string NombreCurso { get; set; }
    public int Duracion { get; set; }
    public bool Activo { get; set; }
    public int? CupoMaximo { get; set; }

    // FK y Navegación del Docente
    public int DocenteId { get; set; }
    public Docentes Docente { get; set; }

    // FK y Navegación del Periodo Académico 
    public int PeriodoAcademicoId { get; set; }
    public PeriodoAcademicos PeriodoAcademico { get; set; }

    //FK y Navegacion de Horario
    public int IdHorario { get; set; }
    public Horarios Horarios { get; set; }

    // Colecciones
    public ICollection<Materias> Materias { get; set; } = new List<Materias>();
    public ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
    public ICollection<Asistencias> Asistencias { get; set; } = new List<Asistencias>();
    
}