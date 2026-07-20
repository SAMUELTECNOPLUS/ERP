using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Inscripcion.Domain.Entities;

public class CursosConfiguration : IEntityTypeConfiguration<Cursos>
{
    public void Configure(EntityTypeBuilder<Cursos> builder)
    {
        builder.ToTable("Cursos");

        builder.HasKey(c => c.IdCurso);

        builder.Property(c => c.NombreCurso)
            .IsRequired()
            .HasMaxLength(150);

        builder.Property(c => c.Duracion)
            .IsRequired();

        builder.Property(c => c.Activo)
            .IsRequired()
            .HasDefaultValue(true);

        builder.Property(c => c.CupoMaximo)
            .IsRequired(false); 

        //  Relación: Cursos -> Docentes (Muchos a Uno)
        builder.HasOne(c => c.Docente)
            .WithMany() 
            .HasForeignKey(c => c.DocenteId)
            .OnDelete(DeleteBehavior.Restrict); // No queremos borrar un curso si se elimina un docente (o viceversa) sin reasignar

        //  Relación: Cursos -> PeriodoAcademicos (Muchos a Uno)
        builder.HasOne(c => c.PeriodoAcademico)
            .WithMany(pa => pa.Cursos)
            .HasForeignKey(c => c.PeriodoAcademicoId)
            .OnDelete(DeleteBehavior.Restrict);

        //  Relación: Cursos -> Asistencias (Uno a Muchos)
        builder.HasMany(c => c.Asistencias)
            .WithOne(a => a.Cursos)
            .HasForeignKey(a => a.CursoId)
            .OnDelete(DeleteBehavior.Cascade); // Si se llega a borrar el curso, se limpia su historial de asistencia diario

        //  Relación Muchos a Muchos: Cursos <-> Materias
        // EF Core creará una tabla intermedia llamada "CursoMaterias" de forma automática
        builder.HasMany(c => c.Materia)
            .WithMany(); // O .WithMany(m => m.Cursos) si Materias tiene una colección de Cursos
    }
}