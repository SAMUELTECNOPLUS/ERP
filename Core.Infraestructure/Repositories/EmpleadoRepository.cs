using Core.Application.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;
public class EmpleadoRepository : GenericRepository<Empleados>, IEmpleadoRepository
{

    public EmpleadoRepository(DbContext context) : base(context) { }

    public async Task<bool> ExisteCedulaAsync(string cedula)
    {
        return await _set.AnyAsync(c => c.Cedula == cedula);
    }

    public async Task<IEnumerable<Empleados>> GetActivosAsync()
    {
        return await _set.AsNoTracking().Where(a => a.Activo).ToListAsync();
    }

    public async Task<Empleados?> GetByCedulaAsync(string cedula)
    {
        return await _set.FirstOrDefaultAsync(c => c.Cedula == cedula);
    }

    public async Task<IEnumerable<Empleados>> GetByDepartamentoAsync(int departamentoId)
    {
        return await _set.AsNoTracking().Where( d => d.DepartamentoId == departamentoId).ToListAsync();
    }
}
