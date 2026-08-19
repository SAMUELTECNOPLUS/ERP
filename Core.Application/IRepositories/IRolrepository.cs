using Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Repositories;
public interface IRolrepository : IGenericRepository<Roles>
{
    Task<Roles?> GetByIdAsync(int idRol);
    Task<Roles?> GetByNombreAsync(string nombre);
    Task<IEnumerable<Roles>> GetActivosAsync();
    Task<bool> ExistsAsync(string nombre);
}
