using Core.Application.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;
public class MateriaRepository : GenericRepository<Materias>, IMateriaRepository
{
    public MateriaRepository(DbContext context) : base(context){}

    public async Task<bool> ExistsByCodigoAsync(string codigo)
    {
        return await _set.AnyAsync(c => c.Codigo == codigo);
    }
    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _set.AnyAsync(i => i.IdMateria == id);
    }

    public async Task<bool> ExistsByNombreAsync(string nombre)
    {
        return await _set.AnyAsync(n => n.Nombre == nombre);
    }

    public async Task<IReadOnlyList<Materias>> GetActivasAsync()
    {
        return await _set.AsNoTracking().Where(a => a.Activa).ToListAsync();
    }

    public async Task<Materias?> GetByCodigoAsync(string codigo)
    {
        return await _set.FirstOrDefaultAsync(c => c.Codigo == codigo);
    }

    public async Task<IReadOnlyList<Materias>> GetByCreditosAsync(int creditos)
    {
        return await _set.AsNoTracking().Where(c => c.Creditos == creditos).ToListAsync();
    }

    public async Task<IReadOnlyList<Materias>> GetByNombreAsync(string nombre)
    {
        return await _set.AsNoTracking().Where(n => n.Nombre == nombre).ToListAsync();
    }


    public async Task<IReadOnlyList<Materias>> GetInactivasAsync()
    {
        return await _set.AsNoTracking().Where(m => m.Activa).ToListAsync();
    }
}
