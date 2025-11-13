namespace SistemaGestiónAcadémica.Domain.Interfaces
{
    /// <summary>
    /// Interfaz del patrón Unit of Work
    /// Coordina las operaciones de múltiples repositorios en una transacción
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        /// <summary>
        /// Repositorio de estudiantes
        /// </summary>
        IEstudianteRepository Estudiantes { get; }

        /// <summary>
        /// Repositorio de profesores
        /// </summary>
        IProfesorRepository Profesores { get; }

        /// <summary>
        /// Repositorio de asignaturas
        /// </summary>
        IAsignaturaRepository Asignaturas { get; }

        /// <summary>
        /// Repositorio de inscripciones
        /// </summary>
        IInscripcionRepository Inscripciones { get; }

        /// <summary>
        /// Guarda todos los cambios en la base de datos
        /// </summary>
        Task<int> SaveChangesAsync();

        /// <summary>
        /// Inicia una transacción de base de datos
        /// </summary>
        Task BeginTransactionAsync();

        /// <summary>
        /// Confirma la transacción actual
        /// </summary>
        Task CommitTransactionAsync();

        /// <summary>
        /// Revierte la transacción actual
        /// </summary>
        Task RollbackTransactionAsync();
    }
}
