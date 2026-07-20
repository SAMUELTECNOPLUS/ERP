namespace Inscripcion.Domain.Entities
{
    public class Horarios
    {
        public int IdHorario { get; set; }

        public DayOfWeek DiaSemana { get; set; }

        public TimeOnly HoraInicio { get; set; }

        public TimeOnly HoraFin { get; set; }

        public string Aula { get; set; } = string.Empty;

       
        public ICollection<Cursos> Cursos { get; set; } = new List<Cursos>(); //

    }
}