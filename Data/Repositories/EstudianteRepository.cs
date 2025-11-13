using Microsoft.EntityFrameworkCore;
using SistemaGestiónAcadémica.Data.Context;
using SistemaGestiónAcadémica.Domain.Entities;
using SistemaGestiónAcadémica.Domain.Interfaces;

namespace SistemaGestiónAcadémica.Data.Repositories
{
    /// <summary>
    /// Implementación del repositorio de Estudiantes
    /// Hereda del repositorio genérico y agrega métodos especializados
    /// </summary>
    public class EstudianteRepository : Repository<Estudiante>, IEstudianteRepository
    {
        public EstudianteRepository(AcademicDbContext context) : base(context)
        {
        }

        public async Task<Estudiante> GetByMatriculaAsync(string matricula)
        {
            return await _dbSet
                .FirstOrDefaultAsync(e => e.Matricula == matricula);
        }

        public async Task<IEnumerable<Estudiante>> GetByCarreraAsync(string carrera)
        {
            return await _dbSet
                .Where(e => e.Carrera == carrera && e.Activo)
                .OrderBy(e => e.Apellido)
                .ToListAsync();
        }

        public async Task<IEnumerable<Estudiante>> GetBySemestreAsync(int semestre)
        {
            return await _dbSet
                .Where(e => e.Semestre == semestre && e.Activo)
                .OrderBy(e => e.Apellido)
                .ToListAsync();
        }

        public async Task<Estudiante> GetWithInscripcionesAsync(int estudianteId)
        {
            return await _dbSet
                .Include(e => e.Inscripciones)
                    .ThenInclude(i => i.Asignatura)
                .FirstOrDefaultAsync(e => e.Id == estudianteId);
        }

        public async Task<IEnumerable<Estudiante>> GetByPromedioMinimoAsync(decimal promedioMinimo)
        {
            return await _dbSet
                .Where(e => e.PromedioAcumulado >= promedioMinimo && e.Activo)
                .OrderByDescending(e => e.PromedioAcumulado)
                .ToListAsync();
        }
    }
}
