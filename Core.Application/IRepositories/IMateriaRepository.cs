using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Repositories;
public interface IMateriaRepository : IGenericRepository<Materias>
{
    Task<Materias?> GetByIdAsync(int id);
    Task<IReadOnlyList<Materias>> GetActivasAsync();
    Task<IReadOnlyList<Materias>> GetInactivasAsync();
    Task<Materias?> GetByCodigoAsync(string codigo);
    Task<IReadOnlyList<Materias>> GetByNombreAsync(string nombre);
    Task<IReadOnlyList<Materias>> GetByCreditosAsync(int creditos);
    Task<bool> ExistsByIdAsync(int id);
    Task<bool> ExistsByCodigoAsync(string codigo);
    Task<bool> ExistsByNombreAsync(string nombre);

}
