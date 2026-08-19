using Core.Application.Repositories;
using Inscripcion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;
public  class HorarioRepository : GenericRepository<Horarios>,IHorariosRepository
{
    public HorarioRepository(DbContext context) : base(context) { }

    public async Task<bool> ExistsByAulaAsync(string aula)
    {
        return await _set.AnyAsync(a => a.Aula == aula);
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _set.AnyAsync(i => i.IdHorario == id);
    }

    public async Task<IReadOnlyList<Horarios>> GetByAulaAsync(string aula)
    {
        return await _set.AsNoTracking().Where(a => a.Aula == aula).ToListAsync();
    }

    public async Task<IReadOnlyList<Horarios>> GetByDiaAsync(DayOfWeek diaSemana)
    {
        return await _set.AsNoTracking().Where(d => d.DiaSemana == diaSemana).ToListAsync();
    }

    public async Task<IReadOnlyList<Horarios>> GetByRangoHorarioAsync(TimeOnly horaInicio, TimeOnly horaFin)
    {
        return await _set.AsNoTracking().Where(h => h.HoraInicio == horaInicio && h.HoraFin == horaFin).ToListAsync();
    }

    public async Task<IReadOnlyList<Horarios>> GetDisponiblesPorDiaAsync(DayOfWeek diaSemana)
    {
        return await _set.AsNoTracking().Where(d => d.DiaSemana == diaSemana).ToListAsync();
    }
}
