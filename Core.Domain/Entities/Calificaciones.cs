using System;
using Core.Domain;

namespace Inscripcion.Domain.Entities
{
    public class Calificaciones
    {
        public int IdCalificaciones { get; set; }
        public decimal PrimerParcial { get; set; }
        public decimal SegundoParcial { get; set; }
        public decimal Practicas { get; set; }
        public decimal ExamenFinal { get; set; }
        public decimal NotaFinal { get; set; }

        public EstadoCalificacion Estado { get; set; } = EstadoCalificacion.Pendiente;
        public LiteralCalificacion Literal { get; set; } = LiteralCalificacion.SinCalificar;

        public DateTime FechaRegistro { get; set; } = DateTime.UtcNow;
        public string? Observacion { get; set; }

        public int PeriodoAcademicoId { get; set; }
        public PeriodoAcademicos PeriodoAcademico { get; set; }

        public int MatriculaId { get; set; }
        public Matricula Matricula { get; set; }

        public int MateriaId { get; set; }
        public Materias Materia { get; set; }

        public void CalcularResultadoFinal(decimal notaAprobatoria = 70)
        {
            NotaFinal = PrimerParcial + SegundoParcial + Practicas + ExamenFinal;

            Estado = NotaFinal >= notaAprobatoria
                ? EstadoCalificacion.Aprobado
                : EstadoCalificacion.Reprobado;

            Literal = NotaFinal switch
            {
                >= 90 => LiteralCalificacion.A,
                >= 80 => LiteralCalificacion.B,
                >= 70 => LiteralCalificacion.C,
                >= 60 => LiteralCalificacion.D,
                _ => LiteralCalificacion.F
            };
        }
    }

    public enum EstadoCalificacion
    {
        Pendiente = 0,
        Aprobado = 1,
        Reprobado = 2,
        Retirado = 3,
        Incompleto = 4
    }

    public enum LiteralCalificacion
    {
        SinCalificar = 0,
        A = 1,
        B = 2,
        C = 3,
        D = 4,
        F = 5
    }
}