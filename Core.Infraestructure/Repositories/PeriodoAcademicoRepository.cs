using Core.Application.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;
public class PeriodoAcademicoRepository : GenericRepository<PeriodoAcademicos>, IPeriodosAcademicosRepository
{
    public PeriodoAcademicoRepository(DbContext dbcontext) : base(dbcontext)
    {
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _set.AnyAsync(c => c.IdPeriodo == id);
    }

    public async Task<PeriodoAcademicos?> GetActivoAsync()
    {
        return await _set.FirstOrDefaultAsync(s => s.Activo);
    }

    public async Task<IReadOnlyList<PeriodoAcademicos>> GetActivosAsync()
    {
        return await _set.AsNoTracking().Where(p => p.Activo).ToListAsync();
            }

    public async Task<IReadOnlyList<PeriodoAcademicos>> GetByRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin)
    {
        return await _set.AsNoTracking().Where(s => s.FechaInicio == fechaInicio || s.FechaFin == fechaFin).ToListAsync();
    }

    public async Task<IReadOnlyList<PeriodoAcademicos>> GetInactivosAsync()
    {
        return await _set.AsNoTracking().Where(i => !i.Activo).ToListAsync();
    }
}