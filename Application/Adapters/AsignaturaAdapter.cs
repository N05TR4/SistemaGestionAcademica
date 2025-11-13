using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Domain.Entities;

namespace SistemaGestiónAcadémica.Application.Adapters
{
    /// <summary>
    /// Adapter para convertir entidad Asignatura a AsignaturaDto
    /// PATRÓN ESTRUCTURAL: Adapter
    ///
    /// RESPONSABILIDAD:
    /// - Adaptar la entidad de dominio Asignatura al DTO AsignaturaDto
    /// - Incluir información del profesor asociado
    /// - Calcular cupos disponibles
    ///
    /// VENTAJAS:
    /// ✅ Encapsula lógica compleja de navegación (Asignatura -> Profesor)
    /// ✅ Maneja valores nulos de forma segura
    /// ✅ Centraliza cálculos (cupos disponibles)
    /// </summary>
    public class AsignaturaAdapter : IEntityToDtoAdapter<Asignatura, AsignaturaDto>
    {
        /// <summary>
        /// Adapta una Asignatura a AsignaturaDto
        /// </summary>
        public AsignaturaDto Adapt(Asignatura entity)
        {
            if (entity == null)
                return null;

            return new AsignaturaDto
            {
                Id = entity.Id,
                Codigo = entity.Codigo,
                Nombre = entity.Nombre,
                Creditos = entity.Creditos,
                CuposDisponibles = entity.ObtenerCuposDisponibles(),
                // ✅ Navegación segura: Maneja el caso cuando Profesor es null
                NombreProfesor = entity.Profesor?.ObtenerNombreCompleto()
            };
        }

        /// <summary>
        /// Adapta una colección de Asignaturas a AsignaturaDtos
        /// </summary>
        public IEnumerable<AsignaturaDto> Adapt(IEnumerable<Asignatura> entities)
        {
            if (entities == null)
                return Enumerable.Empty<AsignaturaDto>();

            return entities.Select(a => Adapt(a)).ToList();
        }
    }
}
