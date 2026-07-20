using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace Core.Infraestructure.Configuration;
public class AsistenciaDetalleConfiguracion : IEntityTypeConfiguration<AsistenciaDetalles>
{
    public void Configure(EntityTypeBuilder<AsistenciaDetalles> builder)
    {

        builder.ToTable("AsistenciasDetalle");
        builder.HasKey(a => a.IdAsistenciaDetallada);


        builder.Property(ad => ad.Presente)
            .IsRequired();
        builder.Property(ad => ad.Observacion)
            .HasMaxLength(250)
            .IsRequired(false);


    }
}   
