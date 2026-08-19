using Core.Application.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;
public class MatriculaRepository : GenericRepository<Matricula>, IMatrciulaRepository
{
    public MatriculaRepository(DbContext context) : base(context) { }

    public async Task<bool> ExistsByEstudianteAsync(int estudianteId)
    {
        return await _set.AnyAsync(e => e.EstudianteId == estudianteId);
    }

    public async Task<bool> ExistsByIdAsync(int id)
    {
        return await _set.AnyAsync(i => i.IdMatricula == id);
    }

    public async Task<IReadOnlyList<Matricula>> GetActivasAsync()
    {
        return await _set.AsNoTracking().Where(a => a.Activa).ToListAsync();
    }

    public async Task<IReadOnlyList<Matricula>> GetByCarreraAsync(int carreraId)
    {
        return await _set.AsNoTracking().Where(c => c.CarreraId == carreraId).ToListAsync();
    }

    public async Task<IReadOnlyList<Matricula>> GetByCursoAsync(int cursoId)
    {
        return await _set.AsNoTracking().Where(c => c.Cursos.Any(curso => curso.IdCurso == cursoId)).ToListAsync();
    }

    public async Task<Matricula?> GetByEstudianteAsync(int estudianteId)
    {
        return await _set.FirstOrDefaultAsync(e => e.EstudianteId == estudianteId);
    }

    public async Task<IReadOnlyList<Matricula>> GetByFechaAsync(DateTime fecha)
    {
        return await _set.AsNoTracking().Where(f => f.FechaMatricula == fecha).ToListAsync();
    }

    public async Task<IReadOnlyList<Matricula>> GetByMateriaAsync(int materiaId)
    {
        return await _set.AsNoTracking().Where(m => m.Materias.Any(materias => materias.IdMateria == materiaId)).ToListAsync();
    }

    public async Task<IReadOnlyList<Matricula>> GetByRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin)
    {
        return await _set.AsNoTracking().Where(f => f.FechaMatricula >= fechaInicio && f.FechaMatricula <= fechaFin).ToListAsync();
    }

    public async Task<IReadOnlyList<Matricula>> GetInactivasAsync()
    {
        return await _set.AsNoTracking().Where(a => !a.Activa).ToListAsync();

    }
}
