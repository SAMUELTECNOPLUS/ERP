using Core.Application.Repositories;
using Inscripcion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;
public class DocenteRepository : GenericRepository<Docentes>, IDocenteRepository
{
    public DocenteRepository(DbContext context) : base(context) { }

    public async Task<bool> ExistsByCedulaAsync(string cedula)
    {
        return await _set.AnyAsync(c => c.Cedula == cedula);
    }

    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _set.AnyAsync(e => e.Email == email);
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _set.AnyAsync(i => i.IdDocente == id);
    }

    public async Task<IReadOnlyList<Docentes>> GetActivosAsync()
    {
        return await _set.AsNoTracking().Where(a => a.Activo).ToListAsync();
    }

    public async Task<Docentes?> GetByCedulaAsync(string cedula)
    {
        return await _set.FirstOrDefaultAsync(c => c.Cedula == cedula);
    }

    public async Task<Docentes?> GetByEmailAsync(string email)
    {
        return await _set.FirstOrDefaultAsync(e => e.Email == email);
    }
}
