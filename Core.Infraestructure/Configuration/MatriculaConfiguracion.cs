using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Inscripcion.Domain.Entities;

public class MatriculaConfiguration : IEntityTypeConfiguration<Matricula>
{
    public void Configure(EntityTypeBuilder<Matricula> builder)
    {
        builder.ToTable("Matriculas");

        builder.HasKey(m => m.IdMatricula);

        builder.Property(m => m.FechaMatricula)
            .IsRequired()
            .HasColumnType("date");

        builder.Property(m => m.Activa)
            .IsRequired()
            .HasDefaultValue(true);

        //  Relación: Matricula -> Carreras (Muchos a Uno)
        builder.HasOne(m => m.Carreras)
            .WithMany()
            .HasForeignKey(m => m.CarreraId)
            .OnDelete(DeleteBehavior.Restrict);

        // Relación: Matricula -> Estudiantes (Muchos a Uno)
        builder.HasOne(m => m.Estudiante)
            .WithMany()
            .HasForeignKey(m => m.EstudianteId)
            .OnDelete(DeleteBehavior.Restrict);

        //  Relación Muchos a Muchos: Matricula <-> Cursos
        builder.HasMany(m => m.Cursos)
            .WithMany(c => c.Matriculas);

        // Relación Muchos a Muchos: Matricula <-> Materias
        builder.HasMany(m => m.Materias)
            .WithMany();

        // Relación: Matricula -> Calificaciones (Uno a Muchos)
        builder.HasMany(m => m.Calificaciones)
            .WithOne(c => c.Matricula)
            .HasForeignKey(c => c.MatriculaId)
            .OnDelete(DeleteBehavior.Cascade);

        //  Relación: Matricula -> AsistenciaDetalles (Uno a Muchos)
        builder.HasMany(m => m.AsistenciaDetalles)
            .WithOne(ad => ad.matricula)
            .HasForeignKey(ad => ad.IdMatricula)
            .OnDelete(DeleteBehavior.Cascade);
    }
}