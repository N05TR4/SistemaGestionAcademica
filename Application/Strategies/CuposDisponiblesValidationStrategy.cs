using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Domain.Interfaces;

namespace SistemaGestiónAcadémica.Application.Strategies
{
    /// <summary>
    /// Estrategia de validación: Verifica que la asignatura tenga cupos disponibles
    /// PATRÓN: Strategy (Implementación concreta)
    ///
    /// RESPONSABILIDAD ÚNICA:
    /// - Verificar que haya cupos disponibles en la asignatura
    /// - Prevenir sobre-inscripción
    /// </summary>
    public class CuposDisponiblesValidationStrategy : IInscripcionValidationStrategy
    {
        public string ValidationName => "Validación de Cupos Disponibles";

        public async Task<ValidationResult> ValidateAsync(InscripcionRequestDto request, IUnitOfWork unitOfWork)
        {
            // Obtener asignatura con inscripciones para verificar cupos
            var asignatura = await unitOfWork.Asignaturas.GetWithInscripcionesAsync(request.AsignaturaId);

            if (asignatura == null)
            {
                // Si la asignatura no existe, otra estrategia ya lo habrá detectado
                return ValidationResult.Success();
            }

            if (!asignatura.TieneCuposDisponibles())
            {
                return ValidationResult.Failure(
                    $"La asignatura no tiene cupos disponibles. Cupo máximo: {asignatura.CupoMaximo}");
            }

            return ValidationResult.Success();
        }
    }
}
