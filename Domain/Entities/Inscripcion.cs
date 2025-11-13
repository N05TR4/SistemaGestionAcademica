namespace SistemaGestiónAcadémica.Domain.Entities
{
    /// <summary>
    /// Enumeración para los estados de una inscripción
    /// </summary>
    public enum EstadoInscripcion
    {
        Pendiente,
        Aprobada,
        Rechazada,
        Cancelada,
        Completada
    }

    /// <summary>
    /// Clase que representa la inscripción de un estudiante a una asignatura
    /// Entidad central para el proceso de inscripción
    /// </summary>
    public class Inscripcion
    {
        /// <summary>
        /// Identificador único de la inscripción
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// ID del estudiante inscrito
        /// </summary>
        public int EstudianteId { get; set; }

        /// <summary>
        /// Estudiante inscrito (navegación)
        /// </summary>
        public virtual Estudiante Estudiante { get; set; }

        /// <summary>
        /// ID de la asignatura
        /// </summary>
        public int AsignaturaId { get; set; }

        /// <summary>
        /// Asignatura en la que se inscribe (navegación)
        /// </summary>
        public virtual Asignatura Asignatura { get; set; }

        /// <summary>
        /// Fecha en que se realizó la inscripción
        /// </summary>
        public DateTime FechaInscripcion { get; private set; }

        /// <summary>
        /// Estado actual de la inscripción
        /// </summary>
        public EstadoInscripcion Estado { get; private set; }

        /// <summary>
        /// Calificación final (nullable hasta que se complete el curso)
        /// </summary>
        public decimal? CalificacionFinal { get; private set; }

        /// <summary>
        /// Indica si la inscripción está activa
        /// </summary>
        public bool Activa { get; private set; }

        /// <summary>
        /// Fecha de última actualización
        /// </summary>
        public DateTime? FechaActualizacion { get; private set; }

        /// <summary>
        /// Observaciones o comentarios sobre la inscripción
        /// </summary>
        public string Observaciones { get; set; }

        /// <summary>
        /// Motivo de rechazo o cancelación (si aplica)
        /// </summary>
        public string MotivoRechazo { get; private set; }

        public Inscripcion()
        {
            FechaInscripcion = DateTime.UtcNow;
            FechaActualizacion = DateTime.UtcNow;
            Estado = EstadoInscripcion.Pendiente;
            Activa = true;
        }

        /// <summary>
        /// Aprueba la inscripción
        /// Método encapsulado que controla el cambio de estado
        /// </summary>
        public void Aprobar()
        {
            if (Estado != EstadoInscripcion.Pendiente)
                throw new InvalidOperationException("Solo se pueden aprobar inscripciones pendientes");

            Estado = EstadoInscripcion.Aprobada;
            FechaActualizacion = DateTime.UtcNow;
        }

        /// <summary>
        /// Rechaza la inscripción con un motivo
        /// </summary>
        public void Rechazar(string motivo)
        {
            if (Estado != EstadoInscripcion.Pendiente)
                throw new InvalidOperationException("Solo se pueden rechazar inscripciones pendientes");

            if (string.IsNullOrWhiteSpace(motivo))
                throw new ArgumentException("Debe proporcionar un motivo de rechazo");

            Estado = EstadoInscripcion.Rechazada;
            MotivoRechazo = motivo;
            Activa = false;
            FechaActualizacion = DateTime.UtcNow;
        }

        /// <summary>
        /// Cancela la inscripción
        /// </summary>
        public void Cancelar(string motivo)
        {
            if (Estado == EstadoInscripcion.Completada)
                throw new InvalidOperationException("No se puede cancelar una inscripción completada");

            if (string.IsNullOrWhiteSpace(motivo))
                throw new ArgumentException("Debe proporcionar un motivo de cancelación");

            Estado = EstadoInscripcion.Cancelada;
            MotivoRechazo = motivo;
            Activa = false;
            FechaActualizacion = DateTime.UtcNow;
        }

        /// <summary>
        /// Establece la calificación final y completa la inscripción
        /// </summary>
        public void EstablecerCalificacionFinal(decimal calificacion)
        {
            if (Estado != EstadoInscripcion.Aprobada)
                throw new InvalidOperationException("Solo se puede calificar una inscripción aprobada");

            if (calificacion < 0 || calificacion > 10)
                throw new ArgumentException("La calificación debe estar entre 0 y 10");

            CalificacionFinal = calificacion;
            Estado = EstadoInscripcion.Completada;
            FechaActualizacion = DateTime.UtcNow;
        }

        /// <summary>
        /// Verifica si el estudiante aprobó la asignatura
        /// </summary>
        public bool EstaAprobada(decimal calificacionMinima = 6.0m)
        {
            return CalificacionFinal.HasValue && CalificacionFinal.Value >= calificacionMinima;
        }
    }
}
