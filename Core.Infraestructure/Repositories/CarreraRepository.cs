using Core.Application.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;
public class CarreraRepository : GenericRepository<Carreras>, ICarreraRepository
{
    public CarreraRepository(DbContext context) : base(context) {}

    public async Task<Carreras?> GetByCodigoAsync(string codigo)
    {
        return await _set.FirstOrDefaultAsync(c=> c.Codigo == codigo);
    }

    public async Task<Carreras?> GetByNombreAsync(string nombre)
    {
        return await _set.FirstOrDefaultAsync(c => c.Nombre == nombre);
    }

    public async Task<IEnumerable<Carreras>> GetActivasAsync()
    {
        return await _set
            .Where(c => c.Activa)
            .ToListAsync();
    }

    public async Task<bool> ExistsByCodigoAsync(string codigo)
    {
        return await _set.AnyAsync(c => c.Codigo == codigo);
    }

    public async Task<bool> ExistsByNombreAsync(string nombre)
    {
        return await _set.AnyAsync(c => c.Nombre == nombre);
    }
}
