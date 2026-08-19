using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Repositories;
public interface ICarreraRepository : IGenericRepository<Carreras>
{

    Task<Carreras?> GetByCodigoAsync(string codigo);

    Task<Carreras?> GetByNombreAsync(string nombre);

    Task<IEnumerable<Carreras>> GetActivasAsync();

    Task<bool> ExistsByCodigoAsync(string codigo);

    Task<bool> ExistsByNombreAsync(string nombre);

}
