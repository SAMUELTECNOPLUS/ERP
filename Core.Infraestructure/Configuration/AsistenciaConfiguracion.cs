


using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Core.Infraestructure.Configuration;
public class AsistenciaConfiguracion : IEntityTypeConfiguration<Asistencias>
{
    public void Configure(EntityTypeBuilder<Asistencias> builder)
    {
        builder.ToTable("Asistencia");
        builder.HasKey(a => a.IdAsistencias);

        builder.HasOne(a => a.Cursos)
            .WithMany()
            .HasForeignKey(a => a.CursoId);

        builder.Property(a => a.Fecha)
            .IsRequired()
            .HasColumnType("date");

        builder.Property(a => a.Presentes)
            .IsRequired();

        builder.Property(a => a.Observacion)
            .HasMaxLength(250)
            .IsRequired(false);




    }
}
