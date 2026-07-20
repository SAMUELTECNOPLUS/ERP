using Core.Domain;
using Inscripcion.Domain.Entities;
using Microsoft.EntityFrameworkCore;

public class ERPAplicationDbContext : DbContext
{
    public ERPAplicationDbContext(DbContextOptions<ERPAplicationDbContext> options) : base(options) { }

    public DbSet<Asistencias> Asistencias { get; set; } 
    public DbSet<AsistenciaDetalles> AsistenciaDetalles { get; set; }
    public DbSet<Calificaciones> Calificaciones { get; set; }
    public DbSet<Carreras> Carreras { get; set; }
    public DbSet<Cursos> Cursos { get; set; }
    public DbSet<Departamentos> Departamentos { get; set; }
    public DbSet<Docentes> Docentes { get; set; }
    public DbSet<Empleados> Empleados { get; set; }
    public DbSet<Estudiantes> Estudiantes { get; set; }
    public DbSet<Horarios> Horarios { get; set; } 
    public DbSet<Materias> Materias { get; set; } 
    public DbSet<Matricula> Matriculas { get; set; }
    public DbSet<PeriodoAcademicos> PeriodoAcademicos { get; set; }
    public DbSet<Roles> Roles { get; set; }
    public DbSet<Usuarios> Usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ERPAplicationDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}