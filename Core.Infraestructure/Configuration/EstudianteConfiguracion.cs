using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Core.Domain;

public class EstudiantesConfiguration : IEntityTypeConfiguration<Estudiantes>
{
    public void Configure(EntityTypeBuilder<Estudiantes> builder)
    {

        builder.ToTable("Estudiantes");
        builder.HasKey(e => e.IdEstudiante);

        builder.Property(e => e.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.LastName)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Cedula)
            .IsRequired()
            .HasMaxLength(15);

        builder.HasIndex(e => e.Cedula)
            .IsUnique();

        builder.Property(e => e.FechaNacimiento)
            .IsRequired()
            .HasColumnType("date");

        builder.Property(e => e.Direccion)
            .HasMaxLength(250)
            .IsRequired(false);

        builder.Property(e => e.Telefono)
            .IsRequired();

        builder.Property(e => e.Email)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(e => e.FechaIngreso)
            .IsRequired()
            .HasColumnType("date")
            .HasDefaultValueSql("GETDATE()"); 

        builder.Property(e => e.Activo)
            .IsRequired()
            .HasDefaultValue(true); 
    }
}