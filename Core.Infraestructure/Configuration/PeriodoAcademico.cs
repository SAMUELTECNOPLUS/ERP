using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Configuration;
public class PeriodoAcademico : IEntityTypeConfiguration<PeriodoAcademicos>
{
    public void Configure(EntityTypeBuilder<PeriodoAcademicos> builder)
    {
        builder.ToTable("PeriodoAcademico");
        builder.HasKey(p => p.IdPeriodo);

        builder.Property(pa => pa.Nombre)
               .IsRequired()
               .HasMaxLength(100); 

        builder.Property(pa => pa.FechaInicio)
            .IsRequired()
            .HasColumnType("date"); 

        builder.Property(pa => pa.FechaFin)
            .IsRequired()
            .HasColumnType("date");

        builder.Property(pa => pa.Activo)
            .IsRequired()
            .HasDefaultValue(true); // Por defecto, un periodo nuevo puede crearse como activo


        builder.HasMany(pa => pa.Cursos)
            .WithOne(c => c.PeriodoAcademico) // Asumiendo que en la clase Cursos tienes la propiedad: public PeriodoAcademicos PeriodoAcademico { get; set; }
            .HasForeignKey("PeriodoAcademicoId") // Si tu entidad Cursos tiene esta FK de forma explícita o implícita
            .OnDelete(DeleteBehavior.Restrict); // No queremos que al borrar un periodo se borren los cursos por accidente

        // 5. Relación: Periodo -> Calificaciones (Uno a Muchos)
        builder.HasMany(pa => pa.Calificaciones)
            .WithOne(c => c.PeriodoAcademico)
            .HasForeignKey(c => c.PeriodoAcademicoId)
            .OnDelete(DeleteBehavior.Restrict); // Evita la pérdida de notas históricas al eliminar periodos académicos
    }
}
