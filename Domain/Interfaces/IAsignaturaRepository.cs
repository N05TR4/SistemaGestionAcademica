using SistemaGestiónAcadémica.Domain.Entities;

namespace SistemaGestiónAcadémica.Domain.Interfaces
{
    /// <summary>
    /// Interfaz específica para el repositorio de Asignaturas
    /// </summary>
    public interface IAsignaturaRepository : IRepository<Asignatura>
    {
        /// <summary>
        /// Obtiene una asignatura por su código
        /// </summary>
        Task<Asignatura> GetByCodigoAsync(string codigo);

        /// <summary>
        /// Obtiene asignaturas de un profesor específico
        /// </summary>
        Task<IEnumerable<Asignatura>> GetByProfesorAsync(int profesorId);

        /// <summary>
        /// Obtiene asignaturas por semestre
        /// </summary>
        Task<IEnumerable<Asignatura>> GetBySemestreAsync(string semestre, int año);

        /// <summary>
        /// Obtiene una asignatura con sus inscripciones
        /// </summary>
        Task<Asignatura> GetWithInscripcionesAsync(int asignaturaId);

        /// <summary>
        /// Obtiene asignaturas con cupos disponibles
        /// </summary>
        Task<IEnumerable<Asignatura>> GetWithCuposDisponiblesAsync();

        /// <summary>
        /// Obtiene asignaturas activas
        /// </summary>
        Task<IEnumerable<Asignatura>> GetActivasAsync();
    }
}
