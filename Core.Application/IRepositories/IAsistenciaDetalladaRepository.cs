using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Repositories;
public interface IAsistenciaDetalladaRepository : IGenericRepository<AsistenciaDetalles>
{
    Task<IEnumerable<AsistenciaDetalles>> GetDetallesAsistenciaIdAsync(int asistenciaid);
    Task<IEnumerable<AsistenciaDetalles>> GetAsistenciasAlumnosByMesAsync(int idMatricula, int mes, int periodo, bool? soloPresentes = true);
    Task<IEnumerable<AsistenciaDetalles>> GetHistorialByMatriculaAsync(int idmatricula);
    Task<IEnumerable<AsistenciaDetalles>> GetDetallesConEstudianteByAsistenciaIdAsync(int asistenciaId);
    Task<AsistenciaDetalles?> GetByAsistenciaYMatriculaAsync(int asistenciaId, int idMatricula);
    Task<int> GetTotalAusenciasByMatriculaAsync(int idMatricula);
    Task<IEnumerable<AsistenciaDetalles>> GetAusenciasByMatriculaYRangoFechaAsync(int idMatricula, int periodoId);
    Task<bool> ExisteRegistroAsync(int asistenciaId, int idMatricula);
    Task<IEnumerable<AsistenciaDetalles>> GetResumenAsistenciaByCursoAsync(int cursoId, int periodoId);
    Task<decimal> GetPorcentajeAsistenciaAsync(int idMatricula, int periodoId);


}
