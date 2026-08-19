using Core.Application.Repositories;
using Core.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;
public class EstudianteRepository: GenericRepository<Estudiantes>, IEstudianteRepository
{
    public EstudianteRepository(DbContext context) : base(context){}

    public async Task<bool> ExistsByCedula(string cedula)
    {
        return await _set.AnyAsync(c => c.Cedula == cedula);
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _set.AnyAsync(i => i.IdEstudiante == id);
    }

    public async Task<bool> ExistsEmail(string email)
    {
        return await _set.AnyAsync(e => e.Email == email);
    }

    public async Task<IReadOnlyList<Estudiantes>> GetActivosAsync()
    {
        return await _set.AsNoTracking().Where(e => e.Activo).ToListAsync();
    }

    public async Task<IReadOnlyList<Estudiantes>> GetByApellidoAsync(string apellido)
    {
        return await _set.AsNoTracking().Where(a => a.LastName == apellido).ToListAsync();
    }

    public async Task<Estudiantes> GetByCedulaAsync(string cedula)
    {
        return await _set.FirstOrDefaultAsync(c => c.Cedula == cedula);
    }

    public async Task<Estudiantes> GetByEmailAsync(string email)
    {
        return await _set.FirstOrDefaultAsync(e => e.Email == email);
    }

    public async Task<IReadOnlyList<Estudiantes>> GetByNombreAsync(string nombre)
    {
        return await _set.AsNoTracking().Where(n => n.Name == nombre).ToListAsync();
    }

    public async Task<IReadOnlyList<Estudiantes>> GetInactivosAsync()
    {
        return await _set.AsNoTracking().Where(a => !a.Activo).ToListAsync();


    }
}
