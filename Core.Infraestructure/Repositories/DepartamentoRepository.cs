using Core.Application.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;
public class DepartamentoRepository : GenericRepository<Departamentos>, IDepartementoRepository
{
    public DepartamentoRepository(DbContext dbcontext) : base(dbcontext)
    {
    }

    public async Task<bool> ExisteNombreAsync(string nombre)
    {
        return await _set.AnyAsync(n => n.Nombre == nombre);
    }

    public async Task<int> GetCantidadEmpleadosAsync(int idDepartamento)
    {
        return await _set.CountAsync(d => d.IdDepartamento == idDepartamento);
    }

    public async Task<Departamentos?> GetDepartamentoConEmpleadosAsync(int idDepartamento)
    {
        return await _set.AsNoTracking().FirstOrDefaultAsync(d => d.IdDepartamento == idDepartamento);
    }

    public async Task<IEnumerable<Departamentos>> GetDepartamentosActivosAsync()
    {
        return await _set.AsNoTracking().Where(d => d.Activo).ToListAsync();
    }
}
