using SistemaGestiónAcadémica.Domain.Entities;

namespace SistemaGestiónAcadémica.Domain.Factories
{
    /// <summary>
    /// Interfaz del patrón Factory Method para la creación de inscripciones
    /// PATRÓN CREACIONAL: Factory Method
    ///
    /// PROPÓSITO:
    /// - Definir una interfaz para crear objetos Inscripcion
    /// - Permitir que las subclases decidan qué clase instanciar
    /// - Desacoplar la creación de objetos de su uso
    ///
    /// BENEFICIOS:
    /// - Facilita el testing (se puede mockear)
    /// - Permite diferentes tipos de inscripciones en el futuro
    /// - Cumple con el principio Open/Closed
    /// - Cumple con el principio Dependency Inversion
    /// </summary>
    public interface IInscripcionFactory
    {
        /// <summary>
        /// Crea una nueva inscripción básica
        /// </summary>
        /// <param name="estudianteId">ID del estudiante</param>
        /// <param name="asignaturaId">ID de la asignatura</param>
        /// <param name="observaciones">Observaciones opcionales</param>
        /// <returns>Nueva instancia de Inscripcion</returns>
        Inscripcion CreateInscripcion(int estudianteId, int asignaturaId, string observaciones = null);

        /// <summary>
        /// Crea una inscripción con estado inicial específico
        /// </summary>
        /// <param name="estudianteId">ID del estudiante</param>
        /// <param name="asignaturaId">ID de la asignatura</param>
        /// <param name="estadoInicial">Estado inicial de la inscripción</param>
        /// <param name="observaciones">Observaciones opcionales</param>
        /// <returns>Nueva instancia de Inscripcion</returns>
        Inscripcion CreateInscripcionConEstado(
            int estudianteId,
            int asignaturaId,
            EstadoInscripcion estadoInicial,
            string observaciones = null);

        /// <summary>
        /// Método Factory para crear inscripción de prueba (testing)
        /// </summary>
        /// <returns>Inscripción con datos de prueba</returns>
        Inscripcion CreateInscripcionPrueba();
    }
}
