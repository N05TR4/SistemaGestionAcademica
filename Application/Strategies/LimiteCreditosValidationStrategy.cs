using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Domain.Interfaces;

namespace SistemaGestiónAcadémica.Application.Strategies
{
    /// <summary>
    /// Estrategia de validación: Verifica que el estudiante no exceda el límite de créditos
    /// PATRÓN: Strategy (Implementación concreta)
    ///
    /// RESPONSABILIDAD ÚNICA:
    /// - Verificar que el estudiante no exceda el límite de 24 créditos
    /// - Aplicar regla de negocio de carga académica máxima
    /// </summary>
    public class LimiteCreditosValidationStrategy : IInscripcionValidationStrategy
    {
        private const int CREDITOS_MAXIMOS = 24;

        public string ValidationName => "Validación de Límite de Créditos";

        public async Task<ValidationResult> ValidateAsync(InscripcionRequestDto request, IUnitOfWork unitOfWork)
        {
            // Obtener estudiante con inscripciones
            var estudiante = await unitOfWork.Estudiantes.GetWithInscripcionesAsync(request.EstudianteId);

            if (estudiante == null)
            {
                // Si el estudiante no existe, otra estrategia ya lo habrá detectado
                return ValidationResult.Success();
            }

            if (!estudiante.PuedeInscribirse(CREDITOS_MAXIMOS))
            {
                return ValidationResult.Failure(
                    $"El estudiante ha alcanzado el límite de créditos permitidos ({CREDITOS_MAXIMOS})");
            }

            return ValidationResult.Success();
        }
    }
}
