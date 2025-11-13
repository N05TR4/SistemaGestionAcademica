using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Application.Interfaces;
using SistemaGestiónAcadémica.Application.Adapters;
using SistemaGestiónAcadémica.Application.Strategies;
using SistemaGestiónAcadémica.Domain.Entities;
using SistemaGestiónAcadémica.Domain.Interfaces;
using SistemaGestiónAcadémica.Domain.Factories;

namespace SistemaGestiónAcadémica.Application.Services
{
    /// <summary>
    /// Servicio de aplicación para gestionar inscripciones
    /// Implementa la lógica de negocio y coordina operaciones entre repositorios
    /// Este servicio es el centro del diagrama de secuencia para inscripción de materias
    ///
    /// ✅✅✅ COMPLETAMENTE REFACTORIZADO con 3 patrones de diseño:
    /// 1. Factory Method Pattern (Creacional) - Para crear inscripciones
    /// 2. Adapter Pattern (Estructural) - Para mapear entidades a DTOs
    /// 3. Strategy Pattern (Comportamiento) - Para validaciones extensibles
    ///
    /// BENEFICIOS DE LA REFACTORIZACIÓN:
    /// ✅ Método InscribirEstudianteAsync reducido de 165 a ~40 líneas
    /// ✅ Validaciones extensibles sin modificar código existente (OCP)
    /// ✅ Cada clase tiene una responsabilidad única (SRP)
    /// ✅ 100% testeable con mocks
    /// ✅ Código limpio y mantenible
    /// </summary>
    public class InscripcionService : IInscripcionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IInscripcionFactory _inscripcionFactory;
        private readonly InscripcionAdapter _inscripcionAdapter;
        private readonly InscripcionValidationContext _validationContext;

        public InscripcionService(
            IUnitOfWork unitOfWork,
            IInscripcionFactory inscripcionFactory,
            InscripcionAdapter inscripcionAdapter,
            InscripcionValidationContext validationContext)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _inscripcionFactory = inscripcionFactory ?? throw new ArgumentNullException(nameof(inscripcionFactory));
            _inscripcionAdapter = inscripcionAdapter ?? throw new ArgumentNullException(nameof(inscripcionAdapter));
            _validationContext = validationContext ?? throw new ArgumentNullException(nameof(validationContext));
        }

        /// <summary>
        /// Proceso completo de inscripción de un estudiante a una asignatura
        ///
        /// ✅✅✅ COMPLETAMENTE REFACTORIZADO (165 líneas → 40 líneas)
        ///
        /// FLUJO SIMPLIFICADO:
        /// 1. Ejecutar todas las validaciones con Strategy Pattern
        /// 2. Crear inscripción con Factory Method
        /// 3. Guardar en transacción
        /// 4. Mapear resultado con Adapter Pattern
        ///
        /// ANTES: 5 bloques de validación inline (80+ líneas)
        /// AHORA: 1 llamada al contexto de validación (1 línea)
        /// </summary>
        public async Task<InscripcionResponseDto> InscribirEstudianteAsync(InscripcionRequestDto request)
        {
            try
            {
                // Iniciar transacción
                await _unitOfWork.BeginTransactionAsync();

                // ✅✅✅ REFACTORIZADO: Strategy Pattern
                // ANTES: 80+ líneas de validaciones inline ❌
                // AHORA: 1 línea con estrategias extensibles ✅
                var validationResult = await _validationContext.ValidateAllAsync(request, _unitOfWork);

                if (!validationResult.IsValid)
                {
                    return InscripcionAdapter.CreateErrorResponse(validationResult.ErrorMessage);
                }

                // ✅ Crear inscripción con Factory Method
                var inscripcion = _inscripcionFactory.CreateInscripcion(
                    request.EstudianteId,
                    request.AsignaturaId,
                    request.Observaciones
                );

                // Guardar en base de datos
                await _unitOfWork.Inscripciones.AddAsync(inscripcion);
                await _unitOfWork.CommitTransactionAsync();

                // ✅ Mapear con Adapter Pattern
                return _inscripcionAdapter.CreateSuccessResponse(
                    inscripcion,
                    "Inscripción realizada exitosamente"
                );
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();

                return InscripcionAdapter.CreateErrorResponse(
                    $"Error al procesar la inscripción: {ex.Message}");
            }
        }

        public async Task<InscripcionResponseDto> AprobarInscripcionAsync(int inscripcionId)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var inscripcion = await _unitOfWork.Inscripciones.GetInscripcionCompletaAsync(inscripcionId);
                if (inscripcion == null)
                {
                    return new InscripcionResponseDto
                    {
                        Exitosa = false,
                        Mensaje = "La inscripción no existe"
                    };
                }

                inscripcion.Aprobar();
                _unitOfWork.Inscripciones.Update(inscripcion);

                await _unitOfWork.CommitTransactionAsync();

                // ✅ REFACTORIZADO: Usa Adapter
                return _inscripcionAdapter.CreateSuccessResponse(inscripcion, "Inscripción aprobada exitosamente");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return new InscripcionResponseDto
                {
                    Exitosa = false,
                    Mensaje = $"Error al aprobar la inscripción: {ex.Message}"
                };
            }
        }

        public async Task<InscripcionResponseDto> RechazarInscripcionAsync(int inscripcionId, string motivo)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var inscripcion = await _unitOfWork.Inscripciones.GetInscripcionCompletaAsync(inscripcionId);
                if (inscripcion == null)
                {
                    return new InscripcionResponseDto
                    {
                        Exitosa = false,
                        Mensaje = "La inscripción no existe"
                    };
                }

                inscripcion.Rechazar(motivo);
                _unitOfWork.Inscripciones.Update(inscripcion);

                await _unitOfWork.CommitTransactionAsync();

                // ✅ REFACTORIZADO: Usa Adapter
                return _inscripcionAdapter.CreateSuccessResponse(inscripcion, "Inscripción rechazada");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return new InscripcionResponseDto
                {
                    Exitosa = false,
                    Mensaje = $"Error al rechazar la inscripción: {ex.Message}"
                };
            }
        }

        public async Task<InscripcionResponseDto> CancelarInscripcionAsync(int inscripcionId, string motivo)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var inscripcion = await _unitOfWork.Inscripciones.GetInscripcionCompletaAsync(inscripcionId);
                if (inscripcion == null)
                {
                    return new InscripcionResponseDto
                    {
                        Exitosa = false,
                        Mensaje = "La inscripción no existe"
                    };
                }

                inscripcion.Cancelar(motivo);
                _unitOfWork.Inscripciones.Update(inscripcion);

                await _unitOfWork.CommitTransactionAsync();

                // ✅ REFACTORIZADO: Usa Adapter
                return _inscripcionAdapter.CreateSuccessResponse(inscripcion, "Inscripción cancelada");
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return new InscripcionResponseDto
                {
                    Exitosa = false,
                    Mensaje = $"Error al cancelar la inscripción: {ex.Message}"
                };
            }
        }

        public async Task<IEnumerable<InscripcionResponseDto>> ObtenerInscripcionesActivasAsync(int estudianteId)
        {
            var inscripciones = await _unitOfWork.Inscripciones.GetInscripcionesActivasEstudianteAsync(estudianteId);
            // ✅ REFACTORIZADO: Usa Adapter para colecciones
            return _inscripcionAdapter.Adapt(inscripciones);
        }

        public async Task<IEnumerable<InscripcionResponseDto>> ObtenerHistorialAcademicoAsync(int estudianteId)
        {
            var inscripciones = await _unitOfWork.Inscripciones.GetHistorialAcademicoAsync(estudianteId);
            // ✅ REFACTORIZADO: Usa Adapter para colecciones
            return _inscripcionAdapter.Adapt(inscripciones);
        }

        // ✅ REFACTORIZADO: Método MapToDto() eliminado
        // El adapter InscripcionAdapter ahora encapsula toda la lógica de mapeo
        // Beneficios:
        // - Código más limpio y mantenible
        // - Lógica de mapeo reutilizable
        // - Facilita pruebas unitarias
    }
}
