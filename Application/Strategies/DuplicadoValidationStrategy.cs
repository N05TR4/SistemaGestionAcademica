using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Domain.Interfaces;

namespace SistemaGestiónAcadémica.Application.Strategies
{
    /// <summary>
    /// Estrategia de validación: Verifica que no exista inscripción duplicada
    /// PATRÓN: Strategy (Implementación concreta)
    ///
    /// RESPONSABILIDAD ÚNICA:
    /// - Verificar que el estudiante no esté ya inscrito en la asignatura
    /// - Evitar duplicados en el sistema
    /// </summary>
    public class DuplicadoValidationStrategy : IInscripcionValidationStrategy
    {
        public string ValidationName => "Validación de Inscripción Duplicada";

        public async Task<ValidationResult> ValidateAsync(InscripcionRequestDto request, IUnitOfWork unitOfWork)
        {
            // Verificar si ya existe inscripción activa
            var yaInscrito = await unitOfWork.Inscripciones
                .EstudianteInscritoEnAsignaturaAsync(request.EstudianteId, request.AsignaturaId);

            if (yaInscrito)
            {
                return ValidationResult.Failure("El estudiante ya está inscrito en esta asignatura");
            }

            return ValidationResult.Success();
        }
    }
}
