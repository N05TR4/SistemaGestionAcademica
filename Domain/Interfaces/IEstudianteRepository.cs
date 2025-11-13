using SistemaGestiónAcadémica.Domain.Entities;

namespace SistemaGestiónAcadémica.Domain.Interfaces
{
    /// <summary>
    /// Interfaz específica para el repositorio de Estudiantes
    /// Extiende el repositorio genérico con métodos especializados
    /// </summary>
    public interface IEstudianteRepository : IRepository<Estudiante>
    {
        /// <summary>
        /// Obtiene un estudiante por su matrícula
        /// </summary>
        Task<Estudiante> GetByMatriculaAsync(string matricula);

        /// <summary>
        /// Obtiene estudiantes por carrera
        /// </summary>
        Task<IEnumerable<Estudiante>> GetByCarreraAsync(string carrera);

        /// <summary>
        /// Obtiene estudiantes por semestre
        /// </summary>
        Task<IEnumerable<Estudiante>> GetBySemestreAsync(int semestre);

        /// <summary>
        /// Obtiene estudiantes con sus inscripciones activas
        /// </summary>
        Task<Estudiante> GetWithInscripcionesAsync(int estudianteId);

        /// <summary>
        /// Obtiene estudiantes con promedio mayor a un valor específico
        /// </summary>
        Task<IEnumerable<Estudiante>> GetByPromedioMinimoAsync(decimal promedioMinimo);
    }
}
