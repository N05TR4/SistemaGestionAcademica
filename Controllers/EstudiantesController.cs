using Microsoft.AspNetCore.Mvc;
using SistemaGestiónAcadémica.Domain.Interfaces;
using SistemaGestiónAcadémica.Domain.Entities;

namespace SistemaGestiónAcadémica.Controllers
{
    public class EstudiantesController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<EstudiantesController> _logger;

        public EstudiantesController(IUnitOfWork unitOfWork, ILogger<EstudiantesController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        // GET: Estudiantes
        public async Task<IActionResult> Index()
        {
            try
            {
                var estudiantes = await _unitOfWork.Estudiantes.GetAllAsync();
                return View(estudiantes.OrderBy(e => e.Matricula));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de estudiantes");
                TempData["Error"] = "Error al cargar la lista de estudiantes";
                return View(new List<Estudiante>());
            }
        }

        // GET: Estudiantes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var estudiante = await _unitOfWork.Estudiantes.GetWithInscripcionesAsync(id.Value);
                if (estudiante == null)
                {
                    return NotFound();
                }

                return View(estudiante);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener detalles del estudiante {Id}", id);
                TempData["Error"] = "Error al cargar los detalles del estudiante";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Estudiantes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Estudiantes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Apellido,Email,Documento,Telefono,Matricula,Carrera,Semestre")] Estudiante estudiante)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Verificar si ya existe un estudiante con la misma matrícula
                    var existente = await _unitOfWork.Estudiantes.GetByMatriculaAsync(estudiante.Matricula);
                    if (existente != null)
                    {
                        ModelState.AddModelError("Matricula", "Ya existe un estudiante con esta matrícula");
                        return View(estudiante);
                    }

                    estudiante.Activo = true;
                    estudiante.FechaRegistro = DateTime.Now;
                    estudiante.PromedioAcumulado = 0;
                    estudiante.CreditosAcumulados = 0;

                    await _unitOfWork.Estudiantes.AddAsync(estudiante);
                    await _unitOfWork.SaveChangesAsync();

                    TempData["Success"] = "Estudiante creado exitosamente";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el estudiante");
                ModelState.AddModelError("", "Error al crear el estudiante. Por favor, intente nuevamente.");
            }

            return View(estudiante);
        }

        // GET: Estudiantes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var estudiante = await _unitOfWork.Estudiantes.GetByIdAsync(id.Value);
                if (estudiante == null)
                {
                    return NotFound();
                }

                return View(estudiante);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el estudiante {Id} para editar", id);
                TempData["Error"] = "Error al cargar el estudiante";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Estudiantes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Apellido,Email,Documento,Telefono,Matricula,Carrera,Semestre,PromedioAcumulado,CreditosAcumulados,Activo,FechaRegistro")] Estudiante estudiante)
        {
            if (id != estudiante.Id)
            {
                return NotFound();
            }

            try
            {
                if (ModelState.IsValid)
                {
                    // Verificar si la matrícula está siendo cambiada y si ya existe
                    var existente = await _unitOfWork.Estudiantes.GetByIdAsync(id);
                    if (existente != null && existente.Matricula != estudiante.Matricula)
                    {
                        var duplicado = await _unitOfWork.Estudiantes.GetByMatriculaAsync(estudiante.Matricula);
                        if (duplicado != null)
                        {
                            ModelState.AddModelError("Matricula", "Ya existe un estudiante con esta matrícula");
                            return View(estudiante);
                        }
                    }

                    _unitOfWork.Estudiantes.Update(estudiante);
                    await _unitOfWork.SaveChangesAsync();

                    TempData["Success"] = "Estudiante actualizado exitosamente";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el estudiante {Id}", id);
                ModelState.AddModelError("", "Error al actualizar el estudiante. Por favor, intente nuevamente.");
            }

            return View(estudiante);
        }

        // GET: Estudiantes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var estudiante = await _unitOfWork.Estudiantes.GetByIdAsync(id.Value);
                if (estudiante == null)
                {
                    return NotFound();
                }

                return View(estudiante);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el estudiante {Id} para eliminar", id);
                TempData["Error"] = "Error al cargar el estudiante";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Estudiantes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var estudiante = await _unitOfWork.Estudiantes.GetByIdAsync(id);
                if (estudiante != null)
                {
                    // Desactivar en lugar de eliminar para mantener integridad referencial
                    estudiante.Activo = false;
                    _unitOfWork.Estudiantes.Update(estudiante);
                    await _unitOfWork.SaveChangesAsync();

                    TempData["Success"] = "Estudiante desactivado exitosamente";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el estudiante {Id}", id);
                TempData["Error"] = "Error al eliminar el estudiante. Puede tener registros relacionados.";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Estudiantes/HistorialAcademico/5
        public async Task<IActionResult> HistorialAcademico(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var estudiante = await _unitOfWork.Estudiantes.GetWithInscripcionesAsync(id.Value);
                if (estudiante == null)
                {
                    return NotFound();
                }

                return View(estudiante);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el historial académico del estudiante {Id}", id);
                TempData["Error"] = "Error al cargar el historial académico";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
