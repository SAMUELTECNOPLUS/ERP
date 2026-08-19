using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Repositories;
public interface IEmpleadoRepository : IGenericRepository<Empleados>
{
    Task<Empleados?> GetByIdAsync(int id);
    Task<IEnumerable<Empleados>> GetActivosAsync();
    Task<IEnumerable<Empleados>> GetByDepartamentoAsync(int departamentoId);
    Task<Empleados?> GetByCedulaAsync(string cedula);
    Task<bool> ExisteCedulaAsync(string cedula);

}
