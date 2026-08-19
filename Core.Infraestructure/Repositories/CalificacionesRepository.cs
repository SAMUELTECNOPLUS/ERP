using Core.Application.Repositories;
using Inscripcion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;
public class CalificacionesRepository : GenericRepository<Calificaciones>, ICalificacionesRepository
{
    public CalificacionesRepository(DbContext dbContext) : base(dbContext) { }

    public async Task<bool> ExisteCalificacionAsync(int matriculaId, int materiaId, int periodoAcademicoId)
    {
        return await _set.AnyAsync(c => c.MatriculaId == matriculaId && c.MateriaId == materiaId && c.PeriodoAcademicoId == periodoAcademicoId);
    }

    public async Task<IEnumerable<Calificaciones>> GetByMatriculaAsync(int matriculaId)
    {
        return await _set.AsNoTracking().Where(c => c.MatriculaId == matriculaId).ToListAsync();
    }

    public async Task<Calificaciones?> GetByMatriculaMateriaPeriodoAsync(int matriculaId, int materiaId, int periodoAcademicoId)
    {
        return await _set.AsNoTracking().FirstOrDefaultAsync(c => c.MatriculaId == matriculaId && c.MateriaId == materiaId && c.PeriodoAcademicoId == periodoAcademicoId);
    }

}
