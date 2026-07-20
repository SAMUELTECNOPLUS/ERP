using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Core.Domain;

public class EmpleadosConfiguration : IEntityTypeConfiguration<Empleados>
{
    public void Configure(EntityTypeBuilder<Empleados> builder)
    {
        builder.ToTable("Empleados");

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Nombres)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Apellidos)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(e => e.Cedula)
            .IsRequired()
            .HasMaxLength(15);

        builder.HasIndex(e => e.Cedula)
            .IsUnique();

        builder.Property(e => e.Telefono)
            .HasMaxLength(20)
            .IsRequired(false);

        builder.Property(e => e.Email)
            .HasMaxLength(150)
            .IsRequired(false);

        builder.Property(e => e.Cargo)
            .IsRequired()
            .HasMaxLength(100)
            .HasDefaultValue(string.Empty);

        builder.Property(e => e.FechaContratacion)
            .IsRequired()
            .HasColumnType("date")
            .HasDefaultValueSql("GETDATE()"); 

        // Configuración de precisión para el salario monetario (18 enteros, 2 decimales)
        builder.Property(e => e.Salario)
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(e => e.Activo)
            .IsRequired()
            .HasDefaultValue(true);

        //  Relación: Empleados -> Departamentos (Muchos a Uno)
        builder.HasOne(e => e.Departamento)
            .WithMany(d => d.Empleados)
            .HasForeignKey(e => e.DepartamentoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
