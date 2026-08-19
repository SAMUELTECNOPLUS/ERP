using Inscripcion.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Repositories;
public interface IDocenteRepository : IGenericRepository<Docentes>
{
    Task<Docentes?> GetByIdAsync(int id);
    Task<Docentes?> GetByCedulaAsync(string cedula);
    Task<Docentes?> GetByEmailAsync(string email);
    Task<IReadOnlyList<Docentes>> GetActivosAsync();
    Task<bool> ExistsByIdAsync(int id);
    Task<bool> ExistsByCedulaAsync(string cedula);
    Task<bool> ExistsByEmailAsync(string email);

}
