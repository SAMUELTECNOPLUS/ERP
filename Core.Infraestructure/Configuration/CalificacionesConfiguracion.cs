using Inscripcion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Configuration;
public class CalificacionesConfiguracion : IEntityTypeConfiguration<Calificaciones>
{
    public void Configure(EntityTypeBuilder<Calificaciones> builder)
    {
        builder.ToTable("Calificaciones");
        builder.HasKey(c => c.IdCalificaciones);

        builder.Property(c => c.PrimerParcial)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(c => c.SegundoParcial)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(c => c.ExamenFinal)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(c => c.PromedioFinal)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(c => c.NotaFinal)
            .HasPrecision(5, 2)
            .IsRequired();

        builder.Property(c => c.Observacion)
            .HasMaxLength(250)
            .IsRequired(false);

        builder.HasOne(c => c.PeriodoAcademico)
            .WithMany()
            .HasForeignKey(c => c.PeriodoAcademicoId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Matricula)
            .WithMany() 
            .OnDelete(DeleteBehavior.Cascade); // Si se elimina la matrícula de un alumno, se eliminan lógicamente sus notas asociadas

        builder.HasOne(c => c.Materia)
            .WithMany() 
            .HasForeignKey(c => c.MateriaId)
            .OnDelete(DeleteBehavior.Restrict); // Evita eliminar una materia si ya tiene notas registradas




    }
}
