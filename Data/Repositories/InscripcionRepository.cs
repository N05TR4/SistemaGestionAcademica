using Microsoft.EntityFrameworkCore;
using SistemaGestiónAcadémica.Data.Context;
using SistemaGestiónAcadémica.Domain.Entities;
using SistemaGestiónAcadémica.Domain.Interfaces;

namespace SistemaGestiónAcadémica.Data.Repositories
{
    /// <summary>
    /// Implementación del repositorio de Inscripciones
    /// </summary>
    public class InscripcionRepository : Repository<Inscripcion>, IInscripcionRepository
    {
        public InscripcionRepository(AcademicDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Inscripcion>> GetByEstudianteAsync(int estudianteId)
        {
            return await _dbSet
                .Include(i => i.Asignatura)
                    .ThenInclude(a => a.Profesor)
                .Where(i => i.EstudianteId == estudianteId)
                .OrderByDescending(i => i.FechaInscripcion)
                .ToListAsync();
        }

        public async Task<IEnumerable<Inscripcion>> GetByAsignaturaAsync(int asignaturaId)
        {
            return await _dbSet
                .Include(i => i.Estudiante)
                .Where(i => i.AsignaturaId == asignaturaId && i.Activa)
                .OrderBy(i => i.Estudiante.Apellido)
                .ToListAsync();
        }

        public async Task<IEnumerable<Inscripcion>> GetInscripcionesActivasEstudianteAsync(int estudianteId)
        {
            return await _dbSet
                .Include(i => i.Asignatura)
                    .ThenInclude(a => a.Profesor)
                .Where(i => i.EstudianteId == estudianteId && i.Activa)
                .OrderBy(i => i.Asignatura.Nombre)
                .ToListAsync();
        }

        public async Task<bool> EstudianteInscritoEnAsignaturaAsync(int estudianteId, int asignaturaId)
        {
            return await _dbSet
                .AnyAsync(i => i.EstudianteId == estudianteId
                    && i.AsignaturaId == asignaturaId
                    && i.Activa);
        }

        public async Task<IEnumerable<Inscripcion>> GetByEstadoAsync(EstadoInscripcion estado)
        {
            return await _dbSet
                .Include(i => i.Estudiante)
                .Include(i => i.Asignatura)
                .Where(i => i.Estado == estado)
                .OrderByDescending(i => i.FechaInscripcion)
                .ToListAsync();
        }

        public async Task<Inscripcion> GetInscripcionCompletaAsync(int inscripcionId)
        {
            return await _dbSet
                .Include(i => i.Estudiante)
                .Include(i => i.Asignatura)
                    .ThenInclude(a => a.Profesor)
                .FirstOrDefaultAsync(i => i.Id == inscripcionId);
        }

        public async Task<IEnumerable<Inscripcion>> GetHistorialAcademicoAsync(int estudianteId)
        {
            return await _dbSet
                .Include(i => i.Asignatura)
                    .ThenInclude(a => a.Profesor)
                .Where(i => i.EstudianteId == estudianteId)
                .OrderBy(i => i.Asignatura.Año)
                    .ThenBy(i => i.Asignatura.Semestre)
                .ToListAsync();
        }
    }
}
