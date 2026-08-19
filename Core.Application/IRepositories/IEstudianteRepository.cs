using Core.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Repositories;
public interface IEstudianteRepository : IGenericRepository<Estudiantes>
{
    Task<Estudiantes> GetByIdAsync(int id);
    Task<IReadOnlyList<Estudiantes>> GetActivosAsync();
    Task<IReadOnlyList<Estudiantes>> GetInactivosAsync();
    Task<Estudiantes> GetByCedulaAsync(string cedula);
    Task<Estudiantes> GetByEmailAsync(string email);
    Task<IReadOnlyList<Estudiantes>> GetByNombreAsync(string nombre);
    Task<IReadOnlyList<Estudiantes>> GetByApellidoAsync(string apellido);
    Task<bool> ExistsByIdAsync(int id);
    Task<bool> ExistsByCedula(string cedula);
    Task<bool> ExistsEmail(string email);


}
