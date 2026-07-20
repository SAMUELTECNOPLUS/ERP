using Core.Domain;

    public class Carreras
    {
        public int IdCarreras { get; set; }

        public required string Nombre { get; set; }

        public string? Codigo { get; set; }

        public string? Descripcion { get; set; }

        public int DuracionSemestres { get; set; }

        public bool Activa { get; set; } = true;

    public ICollection<Matricula> Matricula { get; set; } = new List<Matricula>(); //
        
    }
