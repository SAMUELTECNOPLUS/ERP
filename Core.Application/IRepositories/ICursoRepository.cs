using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Repositories;
public interface ICursoRepository : IGenericRepository<Cursos>
{
    Task<Cursos?> GetByNombreAsync(string nombreCurso);

    Task<IEnumerable<Cursos>> GetActivosAsync();

    Task<IEnumerable<Cursos>> GetByDocenteAsync(int docenteId);

    Task<IEnumerable<Cursos>> GetByPeriodoAcademicoAsync(int periodoAcademicoId);

    Task<bool> ExistsByNombreAsync(string nombreCurso);

    Task<bool> HayCupoDisponibleAsync(int cursoId);

}
