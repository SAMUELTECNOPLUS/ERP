using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Core.Domain;

public class DepartamentosConfiguration : IEntityTypeConfiguration<Departamentos>
{
    public void Configure(EntityTypeBuilder<Departamentos> builder)
    {
        builder.ToTable("Departamentos");
        builder.HasKey(d => d.IdDepartamento);

        builder.Property(d => d.Nombre)
            .IsRequired();

        builder.Property(d => d.Descripcion)
            .HasMaxLength(250)
            .IsRequired(false); 

        builder.Property(d => d.Activo)
            .IsRequired()
            .HasDefaultValue(true); 

        //  Configuración de Relación (Uno a Muchos)
        builder.HasMany(d => d.Empleados)
            .WithOne(e => e.Departamento)
            .HasForeignKey(e => e.DepartamentoId)
            .OnDelete(DeleteBehavior.Restrict); // Restrict evita borrar el departamento si aún tiene empleados vinculados
    }
}