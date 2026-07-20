using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Inscripcion.Domain.Entities;

public class HorariosConfiguration : IEntityTypeConfiguration<Horarios>
{
    public void Configure(EntityTypeBuilder<Horarios> builder)
    {
        builder.ToTable("Horarios");
        builder.HasKey(h => h.IdHorario);

        builder.Property(h => h.DiaSemana)
            .IsRequired()
            .HasConversion<int>(); // Guarda el enum DayOfWeek como su valor entero (0 = Sunday, 1 = Monday, etc.) en la base de datos

        builder.Property(h => h.HoraInicio)
            .IsRequired()
            .HasColumnType("time"); 

        builder.Property(h => h.HoraFin)
            .IsRequired()
            .HasColumnType("time");

        // Relación: Horarios -> Cursos (Uno a Muchos)
        // Un horario tiene asignados muchos cursos, pero cada curso apunta a un único horario.
        builder.HasMany(h => h.Cursos)
            .WithOne(c => c.Horarios) 
            .HasForeignKey(c => c.IdHorario) 
            .OnDelete(DeleteBehavior.Restrict); // Evita que se borre un horario si hay cursos que todavía lo están usando
    }
}