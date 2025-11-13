using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using SistemaGestiónAcadémica.Domain.Interfaces;
using SistemaGestiónAcadémica.Domain.Entities;

namespace SistemaGestiónAcadémica.Controllers
{
    public class AsignaturasController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<AsignaturasController> _logger;

        public AsignaturasController(IUnitOfWork unitOfWork, ILogger<AsignaturasController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        // GET: Asignaturas
        public async Task<IActionResult> Index()
        {
            try
            {
                var asignaturas = await _unitOfWork.Asignaturas.GetAllAsync();
                return View(asignaturas.OrderBy(a => a.Codigo));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de asignaturas");
                TempData["Error"] = "Error al cargar la lista de asignaturas";
                return View(new List<Asignatura>());
            }
        }

        // GET: Asignaturas/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var asignatura = await _unitOfWork.Asignaturas.GetWithInscripcionesAsync(id.Value);
                if (asignatura == null)
                {
                    return NotFound();
                }

                return View(asignatura);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener detalles de la asignatura {Id}", id);
                TempData["Error"] = "Error al cargar los detalles de la asignatura";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Asignaturas/Create
        public async Task<IActionResult> Create()
        {
            await CargarProfesores();
            return View();
        }

        // POST: Asignaturas/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Codigo,Nombre,Descripcion,Creditos,HorasSemanales,CupoMaximo,ProfesorId,Semestre,Año,Prerrequisitos")] Asignatura asignatura)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Verificar si ya existe una asignatura con el mismo código
                    var existente = await _unitOfWork.Asignaturas.GetByCodigoAsync(asignatura.Codigo);
                    if (existente != null)
                    {
                        ModelState.AddModelError("Codigo", "Ya existe una asignatura con este código");
                        await CargarProfesores(asignatura.ProfesorId);
                        return View(asignatura);
                    }

                    // Verificar que el profesor no exceda el límite de asignaturas
                    if (asignatura.ProfesorId.HasValue)
                    {
                        var profesor = await _unitOfWork.Profesores.GetByIdAsync(asignatura.ProfesorId.Value);
                        if (profesor != null && !profesor.PuedeImpartirAsignatura())
                        {
                            ModelState.AddModelError("ProfesorId", $"El profesor ya tiene el máximo de asignaturas permitidas (4)");
                            await CargarProfesores(asignatura.ProfesorId);
                            return View(asignatura);
                        }
                    }

                    asignatura.Activa = true;
                    await _unitOfWork.Asignaturas.AddAsync(asignatura);
                    await _unitOfWork.SaveChangesAsync();

                    TempData["Success"] = "Asignatura creada exitosamente";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear la asignatura");
                ModelState.AddModelError("", "Error al crear la asignatura. Por favor, intente nuevamente.");
            }

            await CargarProfesores(asignatura.ProfesorId);
            return View(asignatura);
        }

        // GET: Asignaturas/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var asignatura = await _unitOfWork.Asignaturas.GetByIdAsync(id.Value);
                if (asignatura == null)
                {
                    return NotFound();
                }

                await CargarProfesores(asignatura.ProfesorId);
                return View(asignatura);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la asignatura {Id} para editar", id);
                TempData["Error"] = "Error al cargar la asignatura";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Asignaturas/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Codigo,Nombre,Descripcion,Creditos,HorasSemanales,CupoMaximo,ProfesorId,Semestre,Año,Activa,Prerrequisitos")] Asignatura asignatura)
        {
            if (id != asignatura.Id)
            {
                return NotFound();
            }

            try
            {
                if (ModelState.IsValid)
                {
                    // Verificar si el código está siendo cambiado y si ya existe
                    var existente = await _unitOfWork.Asignaturas.GetByIdAsync(id);
                    if (existente != null && existente.Codigo != asignatura.Codigo)
                    {
                        var duplicado = await _unitOfWork.Asignaturas.GetByCodigoAsync(asignatura.Codigo);
                        if (duplicado != null)
                        {
                            ModelState.AddModelError("Codigo", "Ya existe una asignatura con este código");
                            await CargarProfesores(asignatura.ProfesorId);
                            return View(asignatura);
                        }
                    }

                    // Verificar que el profesor no exceda el límite de asignaturas
                    if (asignatura.ProfesorId.HasValue && existente?.ProfesorId != asignatura.ProfesorId)
                    {
                        var profesor = await _unitOfWork.Profesores.GetByIdAsync(asignatura.ProfesorId.Value);
                        if (profesor != null && !profesor.PuedeImpartirAsignatura())
                        {
                            ModelState.AddModelError("ProfesorId", $"El profesor ya tiene el máximo de asignaturas permitidas (4)");
                            await CargarProfesores(asignatura.ProfesorId);
                            return View(asignatura);
                        }
                    }

                    _unitOfWork.Asignaturas.Update(asignatura);
                    await _unitOfWork.SaveChangesAsync();

                    TempData["Success"] = "Asignatura actualizada exitosamente";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar la asignatura {Id}", id);
                ModelState.AddModelError("", "Error al actualizar la asignatura. Por favor, intente nuevamente.");
            }

            await CargarProfesores(asignatura.ProfesorId);
            return View(asignatura);
        }

        // GET: Asignaturas/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var asignatura = await _unitOfWork.Asignaturas.GetByIdAsync(id.Value);
                if (asignatura == null)
                {
                    return NotFound();
                }

                return View(asignatura);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la asignatura {Id} para eliminar", id);
                TempData["Error"] = "Error al cargar la asignatura";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Asignaturas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var asignatura = await _unitOfWork.Asignaturas.GetByIdAsync(id);
                if (asignatura != null)
                {
                    // Desactivar en lugar de eliminar
                    asignatura.Activa = false;
                    _unitOfWork.Asignaturas.Update(asignatura);
                    await _unitOfWork.SaveChangesAsync();

                    TempData["Success"] = "Asignatura desactivada exitosamente";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar la asignatura {Id}", id);
                TempData["Error"] = "Error al eliminar la asignatura. Puede tener inscripciones asociadas.";
                return RedirectToAction(nameof(Index));
            }
        }

        private async Task CargarProfesores(int? profesorSeleccionado = null)
        {
            var profesores = await _unitOfWork.Profesores.GetAllAsync();
            ViewBag.Profesores = new SelectList(
                profesores.Where(p => p.Activo).OrderBy(p => p.Nombre),
                "Id",
                "NombreCompleto",
                profesorSeleccionado
            );
        }
    }
}
