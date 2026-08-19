using Core.Application.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;
public class AsistenciaRepository : GenericRepository<Asistencias>, IAsistenciaRepository
{
    public AsistenciaRepository(DbContext dbcontext) : base(dbcontext) {}

    public async Task<bool> ExisteAsistenciaEnFechaAsync(int cursoId, int peridoId)
    {
        return await _set.AnyAsync(c => c.CursoId == cursoId && c.Cursos.PeriodoAcademicoId == peridoId);
    }

    public async Task<IEnumerable<Asistencias>> GetAsistenciasByCursoIdAsync(int cursoId)
    {
        return await _set.AsNoTracking().Where(a => a.CursoId == cursoId).ToListAsync();
    }

    public async Task<IEnumerable<Asistencias>> GetAsistenciasByCursoYRangoFechaAsync(int cursoId, int peridoId)
    {
        return await _set.AsNoTracking().Where(a => a.CursoId == cursoId && a.Cursos.PeriodoAcademicoId == peridoId).ToListAsync();
    }

    public async Task<IEnumerable<Asistencias>> GetAsistenciasByDocenteYFechaAsync(int docenteId, int peridoId)
    {
        return await _set.AsNoTracking().Where(a => a.Cursos.DocenteId == docenteId && a.Cursos.PeriodoAcademicoId == peridoId).ToListAsync();
    }

    public async Task<IEnumerable<Asistencias>> GetAsistenciasDeHoyByCursoAsync(int cursoId)
    {
        var hoy = DateOnly.FromDateTime(DateTime.Today);

        return await _set.AsNoTracking().Where(c => c.CursoId == cursoId && c.Fecha == hoy).ToListAsync();

    }

    public async Task<IEnumerable<Asistencias>> GetCursosSinAsistenciaByDocenteAsync(int doceteId, int peridoId)
    {
        return await _set.AsNoTracking().Where(c => c.Cursos.DocenteId == doceteId && c.Cursos.PeriodoAcademicoId== peridoId && !c.Asistio).ToListAsync();
    }
}
