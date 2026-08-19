using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Inscripcion.Domain.Entities;

public class MateriasConfiguration : IEntityTypeConfiguration<Materias>
{
    public void Configure(EntityTypeBuilder<Materias> builder)
    {
        // 1. Nombre de la tabla
        builder.ToTable("Materias");

        // 2. Clave Primaria
        builder.HasKey(m => m.IdMateria);

        // 3. Propiedades básicas
        builder.Property(m => m.Nombre)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(m => m.Codigo)
            .HasMaxLength(20)
            .IsRequired(false); // Es opcional según tu entidad, pero le damos un límite corto

        // Crear un índice único en el código de la materia para evitar duplicados (solo si no es nulo)
        builder.HasIndex(m => m.Codigo)
            .IsUnique()
            .HasFilter("[Codigo] IS NOT NULL"); // Filtro para SQL Server que permite múltiples registros nulos si fuera necesario

        builder.Property(m => m.Descripcion)
            .HasMaxLength(500)
            .IsRequired(false);

        builder.Property(m => m.Creditos)
            .IsRequired();

        builder.Property(m => m.Activa)
            .IsRequired()
            .HasDefaultValue(true);



        //  Relación Muchos a Muchos: Materias <-> Cursos
        // De igual forma, mapea la relación de asignación de materias por curso.
        builder.HasMany(c => c.Cursos)
            .WithMany(m => m.Materias)
            .UsingEntity(c => c.ToTable("MateriasCursos"));
    }
}