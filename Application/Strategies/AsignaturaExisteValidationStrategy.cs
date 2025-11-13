using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Domain.Interfaces;

namespace SistemaGestiónAcadémica.Application.Strategies
{
    /// <summary>
    /// Estrategia de validación: Verifica que la asignatura existe y está activa
    /// PATRÓN: Strategy (Implementación concreta)
    ///
    /// RESPONSABILIDAD ÚNICA:
    /// - Validar la existencia de la asignatura
    /// - Validar que la asignatura esté activa
    /// </summary>
    public class AsignaturaExisteValidationStrategy : IInscripcionValidationStrategy
    {
        public string ValidationName => "Validación de Existencia de Asignatura";

        public async Task<ValidationResult> ValidateAsync(InscripcionRequestDto request, IUnitOfWork unitOfWork)
        {
            // Obtener asignatura con inscripciones
            var asignatura = await unitOfWork.Asignaturas.GetWithInscripcionesAsync(request.AsignaturaId);

            if (asignatura == null)
            {
                return ValidationResult.Failure("La asignatura no existe");
            }

            if (!asignatura.Activa)
            {
                return ValidationResult.Failure("La asignatura no está activa");
            }

            return ValidationResult.Success();
        }
    }
}
