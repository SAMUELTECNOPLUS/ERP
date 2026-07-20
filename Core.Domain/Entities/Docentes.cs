namespace Inscripcion.Domain.Entities
{
    public class Docentes
    {
        public int IdDocente { get; set; }
        public required string Nombres { get; set; }
        public required string Cedula { get; set; }
        public string Titulo { get; set; }         
        public string? Especialidad { get; set; }   
        public string Email { get; set; }
        public string? Telefono { get; set; }
        public DateTime FechaContratacion { get; set; }
        public bool Activo { get; set; }

         
        public ICollection<Cursos> Cursos { get; set; } = new List<Cursos>(); //
    }
}