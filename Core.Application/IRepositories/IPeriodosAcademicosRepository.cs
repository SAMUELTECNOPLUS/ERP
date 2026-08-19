using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Inscripcion.Domain.Entities;

namespace Core.Application.Repositories;

public interface IPeriodosAcademicosRepository : IGenericRepository<PeriodoAcademicos>
{
    Task<PeriodoAcademicos?> GetByIdAsync(int id);
    Task<PeriodoAcademicos?> GetActivoAsync();
    Task<IReadOnlyList<PeriodoAcademicos>> GetActivosAsync();
    Task<IReadOnlyList<PeriodoAcademicos>> GetInactivosAsync();
    Task<IReadOnlyList<PeriodoAcademicos>> GetByRangoFechasAsync(DateTime fechaInicio, DateTime fechaFin);
    Task<bool> ExistsByIdAsync(int id);
}