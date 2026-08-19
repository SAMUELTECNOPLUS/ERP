using Core.Application.Repositories;
using Core.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;
public class RolRepository: GenericRepository<Roles>, IRolrepository
{

    public RolRepository(DbContext context) : base(context) { }

    public async Task<bool> ExistsAsync(string nombre)
    {
        return await _set.AnyAsync(n => n.Nombre == nombre);
    }

    public async Task<IEnumerable<Roles>> GetActivosAsync()
    {
        return await _set.AsNoTracking().ToListAsync();
    }

    public async Task<Roles?> GetByNombreAsync(string nombre)
    {
        return await _set.FirstOrDefaultAsync(n => n.Nombre == nombre);
    }
}
