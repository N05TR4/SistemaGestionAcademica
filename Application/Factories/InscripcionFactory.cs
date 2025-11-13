using SistemaGestiónAcadémica.Domain.Entities;
using SistemaGestiónAcadémica.Domain.Factories;

namespace SistemaGestiónAcadémica.Application.Factories
{
    /// <summary>
    /// Implementación concreta del patrón Factory Method para Inscripciones
    /// PATRÓN CREACIONAL: Factory Method
    ///
    /// RESPONSABILIDADES:
    /// - Encapsular la lógica de creación de inscripciones
    /// - Garantizar que las inscripciones se crean con estado válido
    /// - Centralizar la inicialización de objetos complejos
    ///
    /// VENTAJAS sobre 'new Inscripcion()':
    /// ✅ Testeable: Se puede mockear la factory
    /// ✅ Extensible: Fácil agregar nuevos tipos de inscripciones
    /// ✅ SOLID: Cumple con DIP (Dependency Inversion Principle)
    /// ✅ Flexible: Permite cambiar la implementación sin modificar consumidores
    /// </summary>
    public class InscripcionFactory : IInscripcionFactory
    {
        /// <summary>
        /// Crea una nueva inscripción en estado Pendiente (caso por defecto)
        /// </summary>
        public Inscripcion CreateInscripcion(int estudianteId, int asignaturaId, string observaciones = null)
        {
            // ✅ BENEFICIO: Lógica de creación centralizada
            // Si en el futuro necesitamos agregar validaciones o lógica adicional,
            // solo modificamos este método
            return new Inscripcion
            {
                EstudianteId = estudianteId,
                AsignaturaId = asignaturaId,
                Observaciones = observaciones
                // El constructor de Inscripcion establece:
                // - Estado = Pendiente
                // - FechaInscripcion = DateTime.UtcNow
                // - Activa = true
            };
        }

        /// <summary>
        /// Crea una inscripción con un estado inicial específico
        /// Útil para procesos administrativos o migraciones
        /// </summary>
        public Inscripcion CreateInscripcionConEstado(
            int estudianteId,
            int asignaturaId,
            EstadoInscripcion estadoInicial,
            string observaciones = null)
        {
            var inscripcion = new Inscripcion
            {
                EstudianteId = estudianteId,
                AsignaturaId = asignaturaId,
                Observaciones = observaciones
            };

            // ✅ BENEFICIO: Permite crear inscripciones en diferentes estados
            // sin exponer setters públicos en la entidad
            switch (estadoInicial)
            {
                case EstadoInscripcion.Aprobada:
                    inscripcion.Aprobar();
                    break;
                case EstadoInscripcion.Rechazada:
                    inscripcion.Rechazar(observaciones ?? "Rechazada por proceso administrativo");
                    break;
                case EstadoInscripcion.Cancelada:
                    inscripcion.Cancelar(observaciones ?? "Cancelada por proceso administrativo");
                    break;
                // Pendiente es el estado por defecto, no requiere acción
                case EstadoInscripcion.Pendiente:
                default:
                    break;
            }

            return inscripcion;
        }

        /// <summary>
        /// Crea una inscripción de prueba para testing
        /// ✅ BENEFICIO: Facilita la creación de datos de prueba
        /// </summary>
        public Inscripcion CreateInscripcionPrueba()
        {
            return new Inscripcion
            {
                EstudianteId = 1,
                AsignaturaId = 1,
                Observaciones = "Inscripción de prueba generada por Factory"
            };
        }

        // ✅ EXTENSIBILIDAD: En el futuro podemos agregar más métodos factory
        // Por ejemplo:
        // - CreateInscripcionConDescuento()
        // - CreateInscripcionDeIntercambio()
        // - CreateInscripcionDeVerano()
        // Sin modificar el código existente (Open/Closed Principle)
    }
}
