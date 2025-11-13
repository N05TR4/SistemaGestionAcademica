using System.Linq.Expressions;

namespace SistemaGestiónAcadémica.Domain.Interfaces
{
    /// <summary>
    /// Interfaz genérica del patrón Repository
    /// Define las operaciones CRUD básicas para todas las entidades
    /// </summary>
    /// <typeparam name="T">Tipo de entidad</typeparam>
    public interface IRepository<T> where T : class
    {
        /// <summary>
        /// Obtiene una entidad por su ID
        /// </summary>
        Task<T> GetByIdAsync(int id);

        /// <summary>
        /// Obtiene todas las entidades
        /// </summary>
        Task<IEnumerable<T>> GetAllAsync();

        /// <summary>
        /// Busca entidades que cumplan con un predicado
        /// </summary>
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Busca una sola entidad que cumpla con un predicado
        /// </summary>
        Task<T> FindSingleAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Agrega una nueva entidad
        /// </summary>
        Task<T> AddAsync(T entity);

        /// <summary>
        /// Agrega múltiples entidades
        /// </summary>
        Task AddRangeAsync(IEnumerable<T> entities);

        /// <summary>
        /// Actualiza una entidad existente
        /// </summary>
        void Update(T entity);

        /// <summary>
        /// Actualiza múltiples entidades
        /// </summary>
        void UpdateRange(IEnumerable<T> entities);

        /// <summary>
        /// Elimina una entidad
        /// </summary>
        void Remove(T entity);

        /// <summary>
        /// Elimina múltiples entidades
        /// </summary>
        void RemoveRange(IEnumerable<T> entities);

        /// <summary>
        /// Cuenta el número de entidades que cumplen con un predicado
        /// </summary>
        Task<int> CountAsync(Expression<Func<T, bool>> predicate = null);

        /// <summary>
        /// Verifica si existe alguna entidad que cumpla con un predicado
        /// </summary>
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);

        /// <summary>
        /// Obtiene entidades con paginación
        /// </summary>
        Task<IEnumerable<T>> GetPagedAsync(int page, int pageSize);
    }
}
