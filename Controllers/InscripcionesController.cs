using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaGestiónAcadémica.Application.Interfaces;
using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Domain.Interfaces;
using SistemaGestiónAcadémica.Domain.Entities;

namespace SistemaGestiónAcadémica.Controllers
{
    public class InscripcionesController : Controller
    {
        private readonly IInscripcionService _inscripcionService;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<InscripcionesController> _logger;

        public InscripcionesController(
            IInscripcionService inscripcionService,
            IUnitOfWork unitOfWork,
            ILogger<InscripcionesController> logger)
        {
            _inscripcionService = inscripcionService;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        // GET: Inscripciones
        public async Task<IActionResult> Index(string? estado)
        {
            try
            {
                IEnumerable<Inscripcion> inscripciones;

                if (!string.IsNullOrEmpty(estado) && Enum.TryParse<EstadoInscripcion>(estado, out var estadoEnum))
                {
                    inscripciones = await _unitOfWork.Inscripciones.GetByEstadoAsync(estadoEnum);
                }
                else
                {
                    inscripciones = await _unitOfWork.Inscripciones.GetAllAsync();
                }

                ViewBag.EstadoSeleccionado = estado;
                return View(inscripciones.OrderByDescending(i => i.FechaInscripcion));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de inscripciones");
                TempData["Error"] = "Error al cargar la lista de inscripciones";
                return View(new List<Inscripcion>());
            }
        }

        // GET: Inscripciones/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var inscripcion = await _unitOfWork.Inscripciones.GetInscripcionCompletaAsync(id.Value);
                if (inscripcion == null)
                {
                    return NotFound();
                }

                return View(inscripcion);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener detalles de la inscripción {Id}", id);
                TempData["Error"] = "Error al cargar los detalles de la inscripción";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Inscripciones/Create
        public async Task<IActionResult> Create()
        {
            await CargarEstudiantesYAsignaturas();
            return View();
        }

        // POST: Inscripciones/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EstudianteId,AsignaturaId,Observaciones")] InscripcionRequestDto request)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    var response = await _inscripcionService.InscribirEstudianteAsync(request);

                    if (response.Exitosa)
                    {
                        TempData["Success"] = response.Mensaje;
                        return RedirectToAction(nameof(Index));
                    }
                    else
                    {
                        ModelState.AddModelError("", response.Mensaje);
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear la inscripción");
                ModelState.AddModelError("", "Error al crear la inscripción. Por favor, intente nuevamente.");
            }

            await CargarEstudiantesYAsignaturas(request.EstudianteId, request.AsignaturaId);
            return View(request);
        }

        // POST: Inscripciones/Aprobar/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Aprobar(int id)
        {
            try
            {
                var response = await _inscripcionService.AprobarInscripcionAsync(id);

                if (response.Exitosa)
                {
                    TempData["Success"] = response.Mensaje;
                }
                else
                {
                    TempData["Error"] = response.Mensaje;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al aprobar la inscripción {Id}", id);
                TempData["Error"] = "Error al aprobar la inscripción";
            }

            return RedirectToAction(nameof(Details), new { id });
        }

        // GET: Inscripciones/Rechazar/5
        public async Task<IActionResult> Rechazar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var inscripcion = await _unitOfWork.Inscripciones.GetInscripcionCompletaAsync(id.Value);
                if (inscripcion == null)
                {
                    return NotFound();
                }

                return View(inscripcion);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar inscripción para rechazar {Id}", id);
                TempData["Error"] = "Error al cargar la inscripción";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Inscripciones/Rechazar/5
        [HttpPost, ActionName("Rechazar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RechazarConfirmed(int id, string motivoRechazo)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(motivoRechazo))
                {
                    TempData["Error"] = "Debe proporcionar un motivo de rechazo";
                    return RedirectToAction(nameof(Rechazar), new { id });
                }

                var response = await _inscripcionService.RechazarInscripcionAsync(id, motivoRechazo);

                if (response.Exitosa)
                {
                    TempData["Success"] = response.Mensaje;
                }
                else
                {
                    TempData["Error"] = response.Mensaje;
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al rechazar la inscripción {Id}", id);
                TempData["Error"] = "Error al rechazar la inscripción";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Inscripciones/Cancelar/5
        public async Task<IActionResult> Cancelar(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var inscripcion = await _unitOfWork.Inscripciones.GetInscripcionCompletaAsync(id.Value);
                if (inscripcion == null)
                {
                    return NotFound();
                }

                return View(inscripcion);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar inscripción para cancelar {Id}", id);
                TempData["Error"] = "Error al cargar la inscripción";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Inscripciones/Cancelar/5
        [HttpPost, ActionName("Cancelar")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelarConfirmed(int id, string observaciones)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(observaciones))
                {
                    TempData["Error"] = "Debe proporcionar un motivo de cancelación";
                    return RedirectToAction(nameof(Cancelar), new { id });
                }

                var response = await _inscripcionService.CancelarInscripcionAsync(id, observaciones);

                if (response.Exitosa)
                {
                    TempData["Success"] = response.Mensaje;
                }
                else
                {
                    TempData["Error"] = response.Mensaje;
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cancelar la inscripción {Id}", id);
                TempData["Error"] = "Error al cancelar la inscripción";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Inscripciones/EstablecerCalificacion/5
        public async Task<IActionResult> EstablecerCalificacion(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var inscripcion = await _unitOfWork.Inscripciones.GetInscripcionCompletaAsync(id.Value);
                if (inscripcion == null)
                {
                    return NotFound();
                }

                return View(inscripcion);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al cargar inscripción para calificación {Id}", id);
                TempData["Error"] = "Error al cargar la inscripción";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Inscripciones/EstablecerCalificacion/5
        [HttpPost, ActionName("EstablecerCalificacion")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EstablecerCalificacionConfirmed(int id, decimal calificacionFinal)
        {
            try
            {
                var inscripcion = await _unitOfWork.Inscripciones.GetByIdAsync(id);
                if (inscripcion == null)
                {
                    TempData["Error"] = "Inscripción no encontrada";
                    return RedirectToAction(nameof(Index));
                }

                inscripcion.EstablecerCalificacionFinal(calificacionFinal);
                _unitOfWork.Inscripciones.Update(inscripcion);
                await _unitOfWork.SaveChangesAsync();

                TempData["Success"] = $"Calificación {calificacionFinal:F2} registrada exitosamente";
                return RedirectToAction(nameof(Details), new { id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al establecer calificación para inscripción {Id}", id);
                TempData["Error"] = "Error al establecer la calificación";
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task CargarEstudiantesYAsignaturas(int? estudianteSeleccionado = null, int? asignaturaSeleccionada = null)
        {
            var estudiantes = await _unitOfWork.Estudiantes.GetAllAsync();
            var asignaturas = await _unitOfWork.Asignaturas.GetActivasAsync();

            ViewBag.Estudiantes = new SelectList(
                estudiantes.Where(e => e.Activo).OrderBy(e => e.Matricula),
                "Id",
                "NombreCompletoConMatricula",
                estudianteSeleccionado
            );

            ViewBag.Asignaturas = new SelectList(
                asignaturas.OrderBy(a => a.Codigo),
                "Id",
                "NombreConCodigo",
                asignaturaSeleccionada
            );
        }
    }
}
