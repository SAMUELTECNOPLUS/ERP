using Inscripcion.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Repositories;
public interface IHorariosRepository : IGenericRepository<Horarios>
{
    Task<Horarios> GetByIdAsync(int Id);
    Task<IReadOnlyList<Horarios>> GetByDiaAsync(DayOfWeek diaSemana);

    Task<IReadOnlyList<Horarios>> GetByAulaAsync(string aula);

    Task<IReadOnlyList<Horarios>> GetByRangoHorarioAsync(TimeOnly horaInicio, TimeOnly horaFin);

    Task<IReadOnlyList<Horarios>> GetDisponiblesPorDiaAsync(DayOfWeek diaSemana);

    Task<bool> ExistsByIdAsync(int id);
    Task<bool> ExistsByAulaAsync(string aula);

}
