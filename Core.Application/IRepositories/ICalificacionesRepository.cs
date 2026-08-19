    using Inscripcion.Domain.Entities;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;
    using System.Threading.Tasks;

    namespace Core.Application.Repositories;
public interface ICalificacionesRepository
   : IGenericRepository<Calificaciones>
{
    Task<Calificaciones?> GetByIdAsync(int id);
    Task<IEnumerable<Calificaciones>> GetByMatriculaAsync(int matriculaId);
    Task<Calificaciones?> GetByMatriculaMateriaPeriodoAsync(
        int matriculaId, int materiaId, int periodoAcademicoId);
    Task<bool> ExisteCalificacionAsync(
        int matriculaId, int materiaId, int periodoAcademicoId);
}