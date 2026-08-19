using Core.Application.Repositories;
using Core.Application.Repositories.IUnitOfWork;
using Core.Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;

public class UsuarioRepository : GenericRepository<Usuarios>, IUsuarioRepository
{
    public UsuarioRepository(DbContext context) : base(context) { }

    public async Task ActualizarUltimoAccesoAsync(int idUsuario)
    {
        var usuario = await _set.FindAsync(idUsuario);
            if (usuario is null)
            throw new KeyNotFoundException($"El usuario {idUsuario} no existe");

        usuario.UltimoAcceso = DateTime.UtcNow;

    }
    public async Task<bool> ExistsByEmailAsync(string email)
    {
        return await _set.AnyAsync(u => u.Email == email);
    }

    public async Task<bool> ExistsByNombreUsuarioAsync(string nombreUsuario)
    {
        return await _set.AnyAsync(u => u.NombreUsuario == nombreUsuario);
    }

    public async Task<IEnumerable<Usuarios>> GetActivosAsync()
    {
        return await _set
            .Where(u => u.Activo)
            .ToListAsync();
    }

    public async Task<Usuarios?> GetByEmailAsync(string email)
    {
        return await _set
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.Email == email);
    }

    public async Task<Usuarios?> GetByNombreUsuarioAsync(string nombreUsuario)
    {
        return await _set
            .Include(u => u.Rol)
            .FirstOrDefaultAsync(u => u.NombreUsuario == nombreUsuario);
    }

    public async Task<IEnumerable<Usuarios>> GetByRolIdAsync(int rolId)
    {
        return await _set
            .Where(u => u.RolId == rolId)
            .ToListAsync();
    }

    public async Task<Usuarios?> GetByTokenRecuperacionAsync(string token)
    {
        return await _set
            .FirstOrDefaultAsync(u =>
                u.TokenRecuperacion == token &&
                u.ExpiraTokenRecuperacion != null &&
                u.ExpiraTokenRecuperacion > DateTime.UtcNow);
    }
}