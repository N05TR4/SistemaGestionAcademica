using Microsoft.EntityFrameworkCore;
using SistemaGestiónAcadémica.Data.Context;
using SistemaGestiónAcadémica.Domain.Entities;
using SistemaGestiónAcadémica.Domain.Interfaces;

namespace SistemaGestiónAcadémica.Data.Repositories
{
    /// <summary>
    /// Implementación del repositorio de Profesores
    /// </summary>
    public class ProfesorRepository : Repository<Profesor>, IProfesorRepository
    {
        public ProfesorRepository(AcademicDbContext context) : base(context)
        {
        }

        public async Task<Profesor> GetByNumeroEmpleadoAsync(string numeroEmpleado)
        {
            return await _dbSet
                .FirstOrDefaultAsync(p => p.NumeroEmpleado == numeroEmpleado);
        }

        public async Task<IEnumerable<Profesor>> GetByDepartamentoAsync(string departamento)
        {
            return await _dbSet
                .Where(p => p.Departamento == departamento && p.Activo)
                .OrderBy(p => p.Apellido)
                .ToListAsync();
        }

        public async Task<IEnumerable<Profesor>> GetByGradoAcademicoAsync(GradoAcademico grado)
        {
            return await _dbSet
                .Where(p => p.GradoAcademico == grado && p.Activo)
                .OrderBy(p => p.Apellido)
                .ToListAsync();
        }

        public async Task<Profesor> GetWithAsignaturasAsync(int profesorId)
        {
            return await _dbSet
                .Include(p => p.Asignaturas)
                    .ThenInclude(a => a.Inscripciones)
                .FirstOrDefaultAsync(p => p.Id == profesorId);
        }

        public async Task<IEnumerable<Profesor>> GetByEspecialidadAsync(string especialidad)
        {
            return await _dbSet
                .Where(p => p.Especialidad.Contains(especialidad) && p.Activo)
                .OrderBy(p => p.Apellido)
                .ToListAsync();
        }
    }
}
