using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Domain.Entities;

namespace SistemaGestiónAcadémica.Application.Adapters
{
    /// <summary>
    /// Adapter para convertir entidad Estudiante a EstudianteDto
    /// PATRÓN ESTRUCTURAL: Adapter
    ///
    /// RESPONSABILIDAD:
    /// - Adaptar la entidad de dominio Estudiante al DTO EstudianteDto
    /// - Encapsular la lógica de mapeo en un solo lugar
    ///
    /// VENTAJAS:
    /// ✅ Centraliza el mapeo de Estudiante
    /// ✅ Facilita el mantenimiento (un solo lugar para actualizar)
    /// ✅ Reutilizable en múltiples servicios
    /// ✅ Fácil de probar unitariamente
    /// </summary>
    public class EstudianteAdapter : IEntityToDtoAdapter<Estudiante, EstudianteDto>
    {
        /// <summary>
        /// Adapta un Estudiante a EstudianteDto
        /// </summary>
        public EstudianteDto Adapt(Estudiante entity)
        {
            if (entity == null)
                return null;

            return new EstudianteDto
            {
                Id = entity.Id,
                Matricula = entity.Matricula,
                NombreCompleto = entity.ObtenerNombreCompleto(),
                Carrera = entity.Carrera,
                Semestre = entity.Semestre
            };
        }

        /// <summary>
        /// Adapta una colección de Estudiantes a EstudianteDtos
        /// </summary>
        public IEnumerable<EstudianteDto> Adapt(IEnumerable<Estudiante> entities)
        {
            if (entities == null)
                return Enumerable.Empty<EstudianteDto>();

            return entities.Select(e => Adapt(e)).ToList();
        }
    }
}
