
    public class Materias
    {
        public int IdMateria { get; set; }

        public required string Nombre { get; set; }

        public string? Codigo { get; set; }

        public string? Descripcion { get; set; }

        public int Creditos { get; set; }

        public bool Activa { get; set; } = true;

        public ICollection<Matricula> Matriculas = new List<Matricula>();
        public ICollection<Cursos> Cursos = new List<Cursos>();
}
