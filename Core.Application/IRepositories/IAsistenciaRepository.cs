using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Repositories;
public interface IAsistenciaRepository : IGenericRepository<Asistencias>
{
    Task<IEnumerable<Asistencias>> GetAsistenciasByCursoIdAsync(int cursoId);
    Task<IEnumerable<Asistencias>> GetAsistenciasByCursoYRangoFechaAsync(int cursoId, int peridoId);
    Task<bool> ExisteAsistenciaEnFechaAsync(int cursoId, int peridoId);
    Task<IEnumerable<Asistencias>> GetAsistenciasDeHoyByCursoAsync(int cursoId);
    Task<IEnumerable<Asistencias>> GetCursosSinAsistenciaByDocenteAsync(int doceteId, int peridoId);
    Task<IEnumerable<Asistencias>> GetAsistenciasByDocenteYFechaAsync(int docenteId, int peridoId);

}
