
    public class Departamentos
    {
        public int IdDepartamento { get; set; }

        public required string Nombre { get; set; }

        public string? Descripcion { get; set; }

        public bool Activo { get; set; } = true;

        public ICollection<Empleados> Empleados { get; set; } = new List<Empleados>(); //
    }
