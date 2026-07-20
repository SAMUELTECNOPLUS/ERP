using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Inscripcion.Domain.Entities;

public class DocentesConfiguration : IEntityTypeConfiguration<Docentes>
{
    public void Configure(EntityTypeBuilder<Docentes> builder)
    {
        builder.ToTable("Docentes");
        builder.HasKey(d => d.IdDocente);

        builder.Property(d => d.Nombres)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(d => d.Cedula)
            .IsRequired()
            .HasMaxLength(15);

        builder.HasIndex(d => d.Cedula)
            .IsUnique();

        builder.Property(d => d.Titulo)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(d => d.Especialidad)
            .HasMaxLength(100)
            .IsRequired(false); 

        builder.Property(d => d.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(d => d.Telefono)
            .HasMaxLength(20)
            .IsRequired(false);

        builder.Property(d => d.FechaContratacion)
            .IsRequired()
            .HasColumnType("date")
            .HasDefaultValueSql("GETDATE()"); 

        builder.Property(d => d.Activo)
            .IsRequired()
            .HasDefaultValue(true);

        // Relación: Docentes -> Cursos (Uno a Muchos)
        builder.HasMany(d => d.Cursos)
            .WithOne(c => c.Docente)
            .HasForeignKey(c => c.DocenteId)
            .OnDelete(DeleteBehavior.Restrict); // Evita eliminar un docente si todavía tiene cursos asignados
    }
}