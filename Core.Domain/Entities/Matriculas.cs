using Core.Domain;
using Inscripcion.Domain.Entities;

public class Matricula
{
    public int IdMatricula { get; set; }

    public DateTime FechaMatricula { get; set; }

    public bool Activa { get; set; } = true;

    // FK y Navegación de Carrera
    public int CarreraId { get; set; }
    public Carreras Carreras { get; set; }

    // FK y Navegación de Estudiante (Una matrícula pertenece a un único estudiante)
    public int EstudianteId { get; set; }
    public Estudiantes Estudiante { get; set; }

    //

    // Colecciones de Navegación Inversa (Uno a Muchos)
    public ICollection<Calificaciones> Calificaciones { get; set; } = new List<Calificaciones>();
    public ICollection<AsistenciaDetalles> AsistenciaDetalles { get; set; } = new List<AsistenciaDetalles>();

    // Relación Muchos a Muchos: Una matrícula incluye varias materias
    public ICollection<Materias> Materias { get; set; } = new List<Materias>();

    // Relación Muchos a Muchos: Una matrícula puede registrar hasta 3 cursos (¡Volvemos a colección!)
    public ICollection<Cursos> Cursos { get; set; } = new List<Cursos>();
}