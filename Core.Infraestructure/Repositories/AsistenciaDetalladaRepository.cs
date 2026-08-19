using Core.Application.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Infraestructure.Repositories;
public class AsistenciaDetalladaRepository : GenericRepository<AsistenciaDetalles>, IAsistenciaDetalladaRepository
{
  
    public AsistenciaDetalladaRepository(DbContext context) : base(context){}

    public async Task<bool> ExisteRegistroAsync(int asistenciaId, int idMatricula)
    {
        return await _set.AnyAsync(d => d.MatriculaId == idMatricula && d.IdAsistenciaDetallada ==  asistenciaId);   
    }

    public async Task<IEnumerable<AsistenciaDetalles>> GetAsistenciasAlumnosByMesAsync(int idMatricula, int mes, int periodo, bool? soloPresentes = true)
    {
        var query = _set.AsNoTracking().Include(d => d.AsistenciaId).Where(m => m.MatriculaId == idMatricula && m.Asistencia.Fecha.Month == mes && m.Asistencia.Fecha.Year == periodo);

        if (soloPresentes.HasValue)
        {
            query = query.Where(d=> d.Presente == soloPresentes.Value);
        }
        return await query.OrderBy(d=>d.Asistencia.Fecha).ToListAsync();
    }

    public async Task<IEnumerable<AsistenciaDetalles>> GetAusenciasByMatriculaYRangoFechaAsync(int idMatricula, int periodoId)
    {
        return await _set.Where(d => d.MatriculaId == idMatricula).Include(d => d.Presente != true).ToListAsync();
    }

    public async Task<AsistenciaDetalles?> GetByAsistenciaYMatriculaAsync(int asistenciaId, int idMatricula)
    {
        return await _set.FirstOrDefaultAsync(d => d.AsistenciaId == asistenciaId && d.MatriculaId == idMatricula);
    }

    public async Task<IEnumerable<AsistenciaDetalles>> GetDetallesAsistenciaIdAsync(int asistenciaid)
    {
        return await _set
            .AsNoTracking()
            .Where(d => d.AsistenciaId == asistenciaid)
            .ToListAsync();
    }

    public async Task<IEnumerable<AsistenciaDetalles>> GetDetallesConEstudianteByAsistenciaIdAsync(int asistenciaId)
    {
        return await _set
              .AsNoTracking()
              .Include(d => d.Matricula) 
              .Where(d => d.IdAsistenciaDetallada == asistenciaId)
              .ToListAsync();
    }

    public async Task<IEnumerable<AsistenciaDetalles>> GetHistorialByMatriculaAsync(int idmatricula)
    {
        return await _set
            .AsNoTracking()
            .Where(m => m.MatriculaId == idmatricula)
            .ToListAsync();
    }

    public async Task<decimal> GetPorcentajeAsistenciaAsync(int idMatricula, int periodoId)
    {
        var query = await _set.AsNoTracking().Where(a => a.MatriculaId == idMatricula && a.Asistencia.Cursos.PeriodoAcademicoId == periodoId).GroupBy(a => a.MatriculaId).Select(g => new
        {
            totalClases = g.Count(),
            totalPresentes = g.Count(a => a.Presente)
        }).FirstOrDefaultAsync();

        if(query == null || query.totalClases == 0)
        {
            return 0m;
        }

        decimal porcentaje = ((decimal)query.totalClases / query.totalPresentes) * 100m;

        return Math.Round(porcentaje, 2);
    }

    public Task<IEnumerable<AsistenciaDetalles>> GetResumenAsistenciaByCursoAsync(int cursoId, int periodoId)
    {
        throw new NotImplementedException();
    }

    public async Task<int> GetTotalAusenciasByMatriculaAsync(int idMatricula)
    {
        return await _set.AsNoTracking().Where(d => d.MatriculaId == idMatricula).Include(d => !d.Presente).CountAsync();
    }
}
