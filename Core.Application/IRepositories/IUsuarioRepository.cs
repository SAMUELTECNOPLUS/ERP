using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Repositories;
public interface IUsuarioRepository : IGenericRepository<Usuarios>
{
    Task<Usuarios?> GetByIdAsync(int idUsuario);
    Task<Usuarios?> GetByEmailAsync(string email);
    Task<Usuarios?> GetByNombreUsuarioAsync(string nombreUsuario);
    Task<IEnumerable<Usuarios>> GetActivosAsync();
    Task<IEnumerable<Usuarios>> GetByRolIdAsync(int rolId);
    Task<bool> ExistsByEmailAsync(string email);
    Task<bool> ExistsByNombreUsuarioAsync(string nombreUsuario);
    Task<Usuarios?> GetByTokenRecuperacionAsync(string token);
    Task ActualizarUltimoAccesoAsync(int idUsuario);
}
