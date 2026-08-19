using Core.Application.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;
public class CursoRepository : GenericRepository<Cursos>, ICursoRepository
{
    public CursoRepository(DbContext context) : base(context){}

    public async Task<Cursos?> GetByNombreAsync(string nombreCurso)
    {
        return await _set.FirstOrDefaultAsync(c => c.NombreCurso == nombreCurso);
    }

    public async Task<IEnumerable<Cursos>> GetActivosAsync()
    {
        return await _set
            .Where(c => c.Activo)
            .ToListAsync();
    }

    public async Task<IEnumerable<Cursos>> GetByDocenteAsync(int docenteId)
    {
        return await _set
            .Where(c => c.DocenteId == docenteId)
            .ToListAsync();
    }

    public async Task<IEnumerable<Cursos>> GetByPeriodoAcademicoAsync(int periodoAcademicoId)
    {
        return await _set.Where(c => c.PeriodoAcademicoId == periodoAcademicoId)
            .ToListAsync();
    }

    public async Task<bool> ExistsByNombreAsync(string nombreCurso)
    {
        return await _set.AnyAsync(c => c.NombreCurso == nombreCurso);
    }

    public async Task<bool> HayCupoDisponibleAsync(int cursoId)
    {
        return await _set.Where(c => c.IdCurso == cursoId)
            .Select(c => !c.CupoMaximo.HasValue || c.Matriculas.Count < c.CupoMaximo.Value)
            .FirstOrDefaultAsync();
    }
}
