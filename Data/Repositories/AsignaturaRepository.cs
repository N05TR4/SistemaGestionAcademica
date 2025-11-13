using Microsoft.EntityFrameworkCore;
using SistemaGestiónAcadémica.Data.Context;
using SistemaGestiónAcadémica.Domain.Entities;
using SistemaGestiónAcadémica.Domain.Interfaces;

namespace SistemaGestiónAcadémica.Data.Repositories
{
    /// <summary>
    /// Implementación del repositorio de Asignaturas
    /// </summary>
    public class AsignaturaRepository : Repository<Asignatura>, IAsignaturaRepository
    {
        public AsignaturaRepository(AcademicDbContext context) : base(context)
        {
        }

        public async Task<Asignatura> GetByCodigoAsync(string codigo)
        {
            return await _dbSet
                .Include(a => a.Profesor)
                .FirstOrDefaultAsync(a => a.Codigo == codigo);
        }

        public async Task<IEnumerable<Asignatura>> GetByProfesorAsync(int profesorId)
        {
            return await _dbSet
                .Include(a => a.Profesor)
                .Where(a => a.ProfesorId == profesorId && a.Activa)
                .OrderBy(a => a.Nombre)
                .ToListAsync();
        }

        public async Task<IEnumerable<Asignatura>> GetBySemestreAsync(string semestre, int año)
        {
            return await _dbSet
                .Include(a => a.Profesor)
                .Where(a => a.Semestre == semestre && a.Año == año && a.Activa)
                .OrderBy(a => a.Nombre)
                .ToListAsync();
        }

        public async Task<Asignatura> GetWithInscripcionesAsync(int asignaturaId)
        {
            return await _dbSet
                .Include(a => a.Profesor)
                .Include(a => a.Inscripciones)
                    .ThenInclude(i => i.Estudiante)
                .FirstOrDefaultAsync(a => a.Id == asignaturaId);
        }

        public async Task<IEnumerable<Asignatura>> GetWithCuposDisponiblesAsync()
        {
            var asignaturas = await _dbSet
                .Include(a => a.Profesor)
                .Include(a => a.Inscripciones)
                .Where(a => a.Activa)
                .ToListAsync();

            return asignaturas
                .Where(a => a.TieneCuposDisponibles())
                .OrderBy(a => a.Nombre);
        }

        public async Task<IEnumerable<Asignatura>> GetActivasAsync()
        {
            return await _dbSet
                .Include(a => a.Profesor)
                .Where(a => a.Activa)
                .OrderBy(a => a.Nombre)
                .ToListAsync();
        }
    }
}
