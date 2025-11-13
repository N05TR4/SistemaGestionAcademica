namespace SistemaGestiónAcadémica.Application.Adapters
{
    /// <summary>
    /// Interfaz genérica del patrón Adapter
    /// PATRÓN ESTRUCTURAL: Adapter
    ///
    /// PROPÓSITO:
    /// - Convertir la interfaz de una entidad en una interfaz DTO esperada por los clientes
    /// - Permitir que entidades y DTOs trabajen juntos a través de una abstracción
    /// - Separar la lógica de mapeo del servicio principal
    ///
    /// BENEFICIOS:
    /// ✅ Single Responsibility: Cada adapter tiene una sola responsabilidad (mapear)
    /// ✅ Open/Closed: Se pueden agregar nuevos adapters sin modificar código existente
    /// ✅ DRY: Elimina código de mapeo duplicado
    /// ✅ Testeable: Se pueden probar los adapters independientemente
    /// ✅ Reutilizable: Los adapters pueden usarse en múltiples servicios
    /// </summary>
    /// <typeparam name="TEntity">Tipo de entidad de dominio</typeparam>
    /// <typeparam name="TDto">Tipo de DTO (Data Transfer Object)</typeparam>
    public interface IEntityToDtoAdapter<TEntity, TDto>
        where TEntity : class
        where TDto : class
    {
        /// <summary>
        /// Adapta (convierte) una entidad a su representación DTO
        /// </summary>
        /// <param name="entity">Entidad de dominio</param>
        /// <returns>DTO correspondiente</returns>
        TDto Adapt(TEntity entity);

        /// <summary>
        /// Adapta una colección de entidades a DTOs
        /// </summary>
        /// <param name="entities">Colección de entidades</param>
        /// <returns>Colección de DTOs</returns>
        IEnumerable<TDto> Adapt(IEnumerable<TEntity> entities);
    }
}
