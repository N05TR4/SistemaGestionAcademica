using Microsoft.AspNetCore.Mvc;
using SistemaGestiónAcadémica.Domain.Interfaces;
using SistemaGestiónAcadémica.Domain.Entities;

namespace SistemaGestiónAcadémica.Controllers
{
    public class ProfesoresController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<ProfesoresController> _logger;

        public ProfesoresController(IUnitOfWork unitOfWork, ILogger<ProfesoresController> logger)
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        // GET: Profesores
        public async Task<IActionResult> Index()
        {
            try
            {
                var profesores = await _unitOfWork.Profesores.GetAllAsync();
                return View(profesores.OrderBy(p => p.NumeroEmpleado));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener la lista de profesores");
                TempData["Error"] = "Error al cargar la lista de profesores";
                return View(new List<Profesor>());
            }
        }

        // GET: Profesores/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var profesor = await _unitOfWork.Profesores.GetByIdAsync(id.Value);
                if (profesor == null)
                {
                    return NotFound();
                }

                // Cargar las asignaturas del profesor
                var asignaturas = await _unitOfWork.Asignaturas.GetByProfesorAsync(id.Value);
                ViewBag.Asignaturas = asignaturas;

                return View(profesor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener detalles del profesor {Id}", id);
                TempData["Error"] = "Error al cargar los detalles del profesor";
                return RedirectToAction(nameof(Index));
            }
        }

        // GET: Profesores/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Profesores/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Nombre,Apellido,Email,Documento,Telefono,NumeroEmpleado,Departamento,GradoAcademico,Especialidad,Salario,AñosExperiencia")] Profesor profesor)
        {
            try
            {
                if (ModelState.IsValid)
                {
                    // Verificar si ya existe un profesor con el mismo número de empleado
                    var existente = await _unitOfWork.Profesores.GetByNumeroEmpleadoAsync(profesor.NumeroEmpleado);
                    if (existente != null)
                    {
                        ModelState.AddModelError("NumeroEmpleado", "Ya existe un profesor con este número de empleado");
                        return View(profesor);
                    }

                    profesor.Activo = true;
                    profesor.FechaRegistro = DateTime.Now;

                    await _unitOfWork.Profesores.AddAsync(profesor);
                    await _unitOfWork.SaveChangesAsync();

                    TempData["Success"] = "Profesor creado exitosamente";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al crear el profesor");
                ModelState.AddModelError("", "Error al crear el profesor. Por favor, intente nuevamente.");
            }

            return View(profesor);
        }

        // GET: Profesores/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var profesor = await _unitOfWork.Profesores.GetByIdAsync(id.Value);
                if (profesor == null)
                {
                    return NotFound();
                }

                return View(profesor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el profesor {Id} para editar", id);
                TempData["Error"] = "Error al cargar el profesor";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Profesores/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Nombre,Apellido,Email,Documento,Telefono,NumeroEmpleado,Departamento,GradoAcademico,Especialidad,Salario,AñosExperiencia,Activo,FechaRegistro")] Profesor profesor)
        {
            if (id != profesor.Id)
            {
                return NotFound();
            }

            try
            {
                if (ModelState.IsValid)
                {
                    // Verificar si el número de empleado está siendo cambiado y si ya existe
                    var existente = await _unitOfWork.Profesores.GetByIdAsync(id);
                    if (existente != null && existente.NumeroEmpleado != profesor.NumeroEmpleado)
                    {
                        var duplicado = await _unitOfWork.Profesores.GetByNumeroEmpleadoAsync(profesor.NumeroEmpleado);
                        if (duplicado != null)
                        {
                            ModelState.AddModelError("NumeroEmpleado", "Ya existe un profesor con este número de empleado");
                            return View(profesor);
                        }
                    }

                    _unitOfWork.Profesores.Update(profesor);
                    await _unitOfWork.SaveChangesAsync();

                    TempData["Success"] = "Profesor actualizado exitosamente";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al actualizar el profesor {Id}", id);
                ModelState.AddModelError("", "Error al actualizar el profesor. Por favor, intente nuevamente.");
            }

            return View(profesor);
        }

        // GET: Profesores/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            try
            {
                var profesor = await _unitOfWork.Profesores.GetByIdAsync(id.Value);
                if (profesor == null)
                {
                    return NotFound();
                }

                return View(profesor);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al obtener el profesor {Id} para eliminar", id);
                TempData["Error"] = "Error al cargar el profesor";
                return RedirectToAction(nameof(Index));
            }
        }

        // POST: Profesores/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var profesor = await _unitOfWork.Profesores.GetByIdAsync(id);
                if (profesor != null)
                {
                    // Desactivar en lugar de eliminar
                    profesor.Activo = false;
                    _unitOfWork.Profesores.Update(profesor);
                    await _unitOfWork.SaveChangesAsync();

                    TempData["Success"] = "Profesor desactivado exitosamente";
                }

                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error al eliminar el profesor {Id}", id);
                TempData["Error"] = "Error al eliminar el profesor. Puede tener asignaturas asignadas.";
                return RedirectToAction(nameof(Index));
            }
        }
    }
}
