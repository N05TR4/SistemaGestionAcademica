using SistemaGestiónAcadémica.Domain.Entities;

namespace SistemaGestiónAcadémica.Domain.Interfaces
{
    /// <summary>
    /// Interfaz específica para el repositorio de Inscripciones
    /// </summary>
    public interface IInscripcionRepository : IRepository<Inscripcion>
    {
        /// <summary>
        /// Obtiene inscripciones de un estudiante específico
        /// </summary>
        Task<IEnumerable<Inscripcion>> GetByEstudianteAsync(int estudianteId);

        /// <summary>
        /// Obtiene inscripciones de una asignatura específica
        /// </summary>
        Task<IEnumerable<Inscripcion>> GetByAsignaturaAsync(int asignaturaId);

        /// <summary>
        /// Obtiene inscripciones activas de un estudiante
        /// </summary>
        Task<IEnumerable<Inscripcion>> GetInscripcionesActivasEstudianteAsync(int estudianteId);

        /// <summary>
        /// Verifica si un estudiante ya está inscrito en una asignatura
        /// </summary>
        Task<bool> EstudianteInscritoEnAsignaturaAsync(int estudianteId, int asignaturaId);

        /// <summary>
        /// Obtiene inscripciones por estado
        /// </summary>
        Task<IEnumerable<Inscripcion>> GetByEstadoAsync(EstadoInscripcion estado);

        /// <summary>
        /// Obtiene una inscripción completa con estudiante y asignatura
        /// </summary>
        Task<Inscripcion> GetInscripcionCompletaAsync(int inscripcionId);

        /// <summary>
        /// Obtiene el historial académico de un estudiante
        /// </summary>
        Task<IEnumerable<Inscripcion>> GetHistorialAcademicoAsync(int estudianteId);
    }
}
