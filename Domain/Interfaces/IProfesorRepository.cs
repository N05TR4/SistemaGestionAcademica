using SistemaGestiónAcadémica.Domain.Entities;

namespace SistemaGestiónAcadémica.Domain.Interfaces
{
    /// <summary>
    /// Interfaz específica para el repositorio de Profesores
    /// </summary>
    public interface IProfesorRepository : IRepository<Profesor>
    {
        /// <summary>
        /// Obtiene un profesor por su número de empleado
        /// </summary>
        Task<Profesor> GetByNumeroEmpleadoAsync(string numeroEmpleado);

        /// <summary>
        /// Obtiene profesores por departamento
        /// </summary>
        Task<IEnumerable<Profesor>> GetByDepartamentoAsync(string departamento);

        /// <summary>
        /// Obtiene profesores por grado académico
        /// </summary>
        Task<IEnumerable<Profesor>> GetByGradoAcademicoAsync(GradoAcademico grado);

        /// <summary>
        /// Obtiene un profesor con sus asignaturas
        /// </summary>
        Task<Profesor> GetWithAsignaturasAsync(int profesorId);

        /// <summary>
        /// Obtiene profesores con especialidad específica
        /// </summary>
        Task<IEnumerable<Profesor>> GetByEspecialidadAsync(string especialidad);
    }
}
