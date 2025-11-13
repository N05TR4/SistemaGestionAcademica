using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Domain.Interfaces;

namespace SistemaGestiónAcadémica.Application.Strategies
{
    /// <summary>
    /// Contexto del patrón Strategy para validaciones de inscripción
    /// PATRÓN DE COMPORTAMIENTO: Strategy (Context)
    ///
    /// RESPONSABILIDADES:
    /// - Orquestar la ejecución de múltiples estrategias de validación
    /// - Ejecutar validaciones en orden específico
    /// - Detener al primer error (fail-fast)
    /// - Proporcionar resultado consolidado
    ///
    /// BENEFICIOS:
    /// ✅ Coordina estrategias sin conocer sus detalles internos
    /// ✅ Permite ejecutar validaciones en secuencia o en paralelo
    /// ✅ Fácil agregar o quitar validaciones
    /// ✅ Logging centralizado de validaciones
    /// </summary>
    public class InscripcionValidationContext
    {
        private readonly IEnumerable<IInscripcionValidationStrategy> _strategies;

        /// <summary>
        /// Constructor que recibe las estrategias por inyección de dependencias
        /// ✅ SOLID: Dependency Inversion Principle
        /// </summary>
        public InscripcionValidationContext(IEnumerable<IInscripcionValidationStrategy> strategies)
        {
            _strategies = strategies ?? throw new ArgumentNullException(nameof(strategies));
        }

        /// <summary>
        /// Ejecuta todas las estrategias de validación en orden
        /// Detiene al primer error encontrado (fail-fast)
        /// </summary>
        /// <param name="request">Solicitud de inscripción</param>
        /// <param name="unitOfWork">Unit of Work para acceso a datos</param>
        /// <returns>Resultado de validación (éxito o primer error)</returns>
        public async Task<ValidationResult> ValidateAllAsync(InscripcionRequestDto request, IUnitOfWork unitOfWork)
        {
            // ✅ PATRÓN: Fail-Fast
            // Detiene al primer error para mejorar rendimiento
            foreach (var strategy in _strategies)
            {
                var result = await strategy.ValidateAsync(request, unitOfWork);

                if (!result.IsValid)
                {
                    // Retornar inmediatamente al primer error
                    return result;
                }
            }

            // Todas las validaciones pasaron
            return ValidationResult.Success();
        }

        /// <summary>
        /// Ejecuta todas las validaciones y recopila TODOS los errores
        /// Útil para mostrar todos los problemas al usuario de una vez
        /// </summary>
        /// <param name="request">Solicitud de inscripción</param>
        /// <param name="unitOfWork">Unit of Work para acceso a datos</param>
        /// <returns>Lista de todos los resultados de validación</returns>
        public async Task<IEnumerable<ValidationResult>> ValidateAllWithAllErrorsAsync(
            InscripcionRequestDto request,
            IUnitOfWork unitOfWork)
        {
            var results = new List<ValidationResult>();

            foreach (var strategy in _strategies)
            {
                var result = await strategy.ValidateAsync(request, unitOfWork);
                results.Add(result);
            }

            return results;
        }

        /// <summary>
        /// Ejecuta una validación específica por nombre
        /// Útil para testing o validaciones condicionales
        /// </summary>
        public async Task<ValidationResult> ValidateWithStrategyAsync(
            string strategyName,
            InscripcionRequestDto request,
            IUnitOfWork unitOfWork)
        {
            var strategy = _strategies.FirstOrDefault(s =>
                s.ValidationName.Equals(strategyName, StringComparison.OrdinalIgnoreCase));

            if (strategy == null)
            {
                throw new InvalidOperationException($"No se encontró la estrategia de validación: {strategyName}");
            }

            return await strategy.ValidateAsync(request, unitOfWork);
        }

        /// <summary>
        /// Obtiene los nombres de todas las estrategias registradas
        /// Útil para debugging y logging
        /// </summary>
        public IEnumerable<string> GetRegisteredStrategies()
        {
            return _strategies.Select(s => s.ValidationName);
        }
    }
}
