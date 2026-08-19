using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Repositories;
public interface IDepartementoRepository : IGenericRepository<Departamentos>
{
    Task<IEnumerable<Departamentos>> GetDepartamentosActivosAsync();
    Task<Departamentos?> GetDepartamentoConEmpleadosAsync(int idDepartamento);
    Task<bool> ExisteNombreAsync(string nombre);
    Task<int> GetCantidadEmpleadosAsync(int idDepartamento);


}
