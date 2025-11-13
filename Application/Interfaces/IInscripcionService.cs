using SistemaGestiónAcadémica.Application.DTOs;

namespace SistemaGestiónAcadémica.Application.Interfaces
{
    /// <summary>
    /// Interfaz del servicio de inscripciones
    /// Define la lógica de negocio para el proceso de inscripción
    /// </summary>
    public interface IInscripcionService
    {
        /// <summary>
        /// Inscribe a un estudiante en una asignatura
        /// Aplica todas las validaciones y reglas de negocio
        /// </summary>
        Task<InscripcionResponseDto> InscribirEstudianteAsync(InscripcionRequestDto request);

        /// <summary>
        /// Aprueba una inscripción pendiente
        /// </summary>
        Task<InscripcionResponseDto> AprobarInscripcionAsync(int inscripcionId);

        /// <summary>
        /// Rechaza una inscripción pendiente
        /// </summary>
        Task<InscripcionResponseDto> RechazarInscripcionAsync(int inscripcionId, string motivo);

        /// <summary>
        /// Cancela una inscripción activa
        /// </summary>
        Task<InscripcionResponseDto> CancelarInscripcionAsync(int inscripcionId, string motivo);

        /// <summary>
        /// Obtiene las inscripciones activas de un estudiante
        /// </summary>
        Task<IEnumerable<InscripcionResponseDto>> ObtenerInscripcionesActivasAsync(int estudianteId);

        /// <summary>
        /// Obtiene el historial académico completo de un estudiante
        /// </summary>
        Task<IEnumerable<InscripcionResponseDto>> ObtenerHistorialAcademicoAsync(int estudianteId);
    }
}
