using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Domain.Entities;

namespace SistemaGestiónAcadémica.Application.Adapters
{
    /// <summary>
    /// Adapter para convertir entidad Inscripcion a InscripcionResponseDto
    /// PATRÓN ESTRUCTURAL: Adapter (Composición de Adapters)
    ///
    /// RESPONSABILIDAD:
    /// - Adaptar la entidad compleja Inscripcion al DTO InscripcionResponseDto
    /// - Componer otros adapters (EstudianteAdapter, AsignaturaAdapter)
    /// - Agregar información contextual (exitosa, mensaje)
    ///
    /// PATRÓN DE COMPOSICIÓN:
    /// Este adapter utiliza otros adapters internamente, demostrando
    /// el principio de composición sobre herencia
    ///
    /// VENTAJAS:
    /// ✅ Elimina el método MapToDto() duplicado del servicio
    /// ✅ Reutiliza adapters existentes (EstudianteAdapter, AsignaturaAdapter)
    /// ✅ Maneja navegaciones complejas de forma segura
    /// ✅ Centraliza toda la lógica de mapeo
    /// </summary>
    public class InscripcionAdapter : IEntityToDtoAdapter<Inscripcion, InscripcionResponseDto>
    {
        private readonly IEntityToDtoAdapter<Estudiante, EstudianteDto> _estudianteAdapter;
        private readonly IEntityToDtoAdapter<Asignatura, AsignaturaDto> _asignaturaAdapter;

        /// <summary>
        /// Constructor que recibe los adapters necesarios por inyección de dependencias
        /// ✅ SOLID: Dependency Inversion Principle
        /// </summary>
        public InscripcionAdapter(
            IEntityToDtoAdapter<Estudiante, EstudianteDto> estudianteAdapter,
            IEntityToDtoAdapter<Asignatura, AsignaturaDto> asignaturaAdapter)
        {
            _estudianteAdapter = estudianteAdapter ?? throw new ArgumentNullException(nameof(estudianteAdapter));
            _asignaturaAdapter = asignaturaAdapter ?? throw new ArgumentNullException(nameof(asignaturaAdapter));
        }

        /// <summary>
        /// Adapta una Inscripcion a InscripcionResponseDto
        /// ✅ Versión sobrecargada para incluir información de éxito y mensaje
        /// </summary>
        public InscripcionResponseDto Adapt(Inscripcion entity, bool exitosa = true, string mensaje = "")
        {
            if (entity == null)
                return null;

            return new InscripcionResponseDto
            {
                Id = entity.Id,
                Exitosa = exitosa,
                Mensaje = mensaje,
                EstadoInscripcion = entity.Estado.ToString(),
                FechaInscripcion = entity.FechaInscripcion,
                // ✅ COMPOSICIÓN: Usa otros adapters para mapear entidades relacionadas
                Estudiante = entity.Estudiante != null
                    ? _estudianteAdapter.Adapt(entity.Estudiante)
                    : null,
                Asignatura = entity.Asignatura != null
                    ? _asignaturaAdapter.Adapt(entity.Asignatura)
                    : null
            };
        }

        /// <summary>
        /// Implementación de la interfaz base (sin información adicional)
        /// </summary>
        public InscripcionResponseDto Adapt(Inscripcion entity)
        {
            return Adapt(entity, true, string.Empty);
        }

        /// <summary>
        /// Adapta una colección de Inscripciones
        /// </summary>
        public IEnumerable<InscripcionResponseDto> Adapt(IEnumerable<Inscripcion> entities)
        {
            if (entities == null)
                return Enumerable.Empty<InscripcionResponseDto>();

            return entities.Select(i => Adapt(i)).ToList();
        }

        /// <summary>
        /// Método helper para crear un DTO de error
        /// ✅ BENEFICIO: Centraliza la creación de respuestas de error
        /// </summary>
        public static InscripcionResponseDto CreateErrorResponse(string mensaje)
        {
            return new InscripcionResponseDto
            {
                Exitosa = false,
                Mensaje = mensaje
            };
        }

        /// <summary>
        /// Método helper para crear un DTO de éxito
        /// ✅ BENEFICIO: Centraliza la creación de respuestas exitosas
        /// </summary>
        public InscripcionResponseDto CreateSuccessResponse(Inscripcion inscripcion, string mensaje)
        {
            return Adapt(inscripcion, true, mensaje);
        }
    }
}
