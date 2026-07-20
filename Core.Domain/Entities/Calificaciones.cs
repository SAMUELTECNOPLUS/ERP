using Core.Domain;

namespace Inscripcion.Domain.Entities
{
    public class Calificaciones
    {
        public int IdCalificaciones { get; set; }

        public decimal PrimerParcial { get; set; }
        public decimal SegundoParcial { get; set; }
        public decimal ExamenFinal { get; set; }
        public decimal PromedioFinal { get; set; }
        public decimal NotaFinal { get; set; }
        public string? Observacion { get; set; }

        // 1. ¿De qué período es esta calificación?
        public int PeriodoAcademicoId { get; set; }
        public PeriodoAcademicos PeriodoAcademico { get; set; }

        // 2. ¿A qué estudiante (su matrícula activa) le pertenece?
        public int MatriculaId { get; set; }
        public Matricula Matricula { get; set; }

        // 3. ¿De qué MATERIA específica es esta nota? (¡Este es el cambio clave!)
        public int MateriaId { get; set; }
        public Materias Materia { get; set; }
    }
}