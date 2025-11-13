using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Domain.Interfaces;

namespace SistemaGestiónAcadémica.Application.Strategies
{
    /// <summary>
    /// Interfaz del patrón Strategy para validaciones de inscripción
    /// PATRÓN DE COMPORTAMIENTO: Strategy
    ///
    /// PROPÓSITO:
    /// - Definir una familia de algoritmos (validaciones)
    /// - Encapsular cada algoritmo en una clase separada
    /// - Hacerlos intercambiables y extensibles
    ///
    /// BENEFICIOS:
    /// ✅ Open/Closed Principle: Se pueden agregar nuevas validaciones sin modificar código existente
    /// ✅ Single Responsibility: Cada estrategia tiene una sola responsabilidad
    /// ✅ Testeable: Cada validación se puede probar independientemente
    /// ✅ Reutilizable: Las validaciones pueden usarse en diferentes contextos
    /// ✅ Composable: Se pueden combinar validaciones fácilmente
    /// </summary>
    public interface IInscripcionValidationStrategy
    {
        /// <summary>
        /// Ejecuta la validación de forma asíncrona
        /// </summary>
        /// <param name="request">Datos de la solicitud de inscripción</param>
        /// <param name="unitOfWork">Unit of Work para acceder a repositorios</param>
        /// <returns>Resultado de la validación</returns>
        Task<ValidationResult> ValidateAsync(InscripcionRequestDto request, IUnitOfWork unitOfWork);

        /// <summary>
        /// Nombre descriptivo de la validación (para logging/debugging)
        /// </summary>
        string ValidationName { get; }
    }
}
