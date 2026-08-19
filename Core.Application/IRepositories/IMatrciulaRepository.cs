using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Repositories;
public interface IMatrciulaRepository : IGenericRepository<Matricula>
{
    Task<Matricula?> GetByIdAsync(int id);
    Task<IReadOnlyList<Matricula>> GetAllAsync();
    Task<IReadOnlyList<Matricula>> GetActivasAsync();
    Task<IReadOnlyList<Matricula>> GetInactivasAsync();

    Task<Matricula?> GetByEstudianteAsync(int estudianteId);

    Task<IReadOnlyList<Matricula>> GetByCarreraAsync(int carreraId);

    Task<IReadOnlyList<Matricula>> GetByFechaAsync(DateTime fecha);

    Task<IReadOnlyList<Matricula>> GetByRangoFechasAsync(
        DateTime fechaInicio,
        DateTime fechaFin);

    Task<IReadOnlyList<Matricula>> GetByMateriaAsync(int materiaId);

    Task<IReadOnlyList<Matricula>> GetByCursoAsync(int cursoId);

    Task<bool> ExistsByIdAsync(int id);

    Task<bool> ExistsByEstudianteAsync(int estudianteId);

}
