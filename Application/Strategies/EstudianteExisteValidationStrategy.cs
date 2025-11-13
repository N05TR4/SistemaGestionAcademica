using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Domain.Interfaces;

namespace SistemaGestiónAcadémica.Application.Strategies
{
    /// <summary>
    /// Estrategia de validación: Verifica que el estudiante existe y está activo
    /// PATRÓN: Strategy (Implementación concreta)
    ///
    /// RESPONSABILIDAD ÚNICA:
    /// - Validar la existencia del estudiante
    /// - Validar que el estudiante esté activo
    /// </summary>
    public class EstudianteExisteValidationStrategy : IInscripcionValidationStrategy
    {
        public string ValidationName => "Validación de Existencia de Estudiante";

        public async Task<ValidationResult> ValidateAsync(InscripcionRequestDto request, IUnitOfWork unitOfWork)
        {
            // Obtener estudiante con sus inscripciones
            var estudiante = await unitOfWork.Estudiantes.GetWithInscripcionesAsync(request.EstudianteId);

            if (estudiante == null)
            {
                return ValidationResult.Failure("El estudiante no existe");
            }

            if (!estudiante.Activo)
            {
                return ValidationResult.Failure("El estudiante no está activo en el sistema");
            }

            return ValidationResult.Success();
        }
    }
}
