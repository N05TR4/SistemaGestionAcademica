using Microsoft.EntityFrameworkCore.Storage;
using SistemaGestiónAcadémica.Data.Context;
using SistemaGestiónAcadémica.Domain.Interfaces;

namespace SistemaGestiónAcadémica.Data.Repositories
{
    /// <summary>
    /// Implementación del patrón Unit of Work
    /// Coordina el trabajo de múltiples repositorios y mantiene una transacción consistente
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AcademicDbContext _context;
        private IDbContextTransaction _transaction;

        private IEstudianteRepository _estudianteRepository;
        private IProfesorRepository _profesorRepository;
        private IAsignaturaRepository _asignaturaRepository;
        private IInscripcionRepository _inscripcionRepository;

        public UnitOfWork(AcademicDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Lazy initialization del repositorio de estudiantes
        /// </summary>
        public IEstudianteRepository Estudiantes
        {
            get
            {
                return _estudianteRepository ??= new EstudianteRepository(_context);
            }
        }

        /// <summary>
        /// Lazy initialization del repositorio de profesores
        /// </summary>
        public IProfesorRepository Profesores
        {
            get
            {
                return _profesorRepository ??= new ProfesorRepository(_context);
            }
        }

        /// <summary>
        /// Lazy initialization del repositorio de asignaturas
        /// </summary>
        public IAsignaturaRepository Asignaturas
        {
            get
            {
                return _asignaturaRepository ??= new AsignaturaRepository(_context);
            }
        }

        /// <summary>
        /// Lazy initialization del repositorio de inscripciones
        /// </summary>
        public IInscripcionRepository Inscripciones
        {
            get
            {
                return _inscripcionRepository ??= new InscripcionRepository(_context);
            }
        }

        /// <summary>
        /// Guarda todos los cambios pendientes en la base de datos
        /// </summary>
        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        /// <summary>
        /// Inicia una nueva transacción
        /// </summary>
        public async Task BeginTransactionAsync()
        {
            _transaction = await _context.Database.BeginTransactionAsync();
        }

        /// <summary>
        /// Confirma la transacción actual
        /// </summary>
        public async Task CommitTransactionAsync()
        {
            try
            {
                await SaveChangesAsync();

                if (_transaction != null)
                {
                    await _transaction.CommitAsync();
                }
            }
            catch
            {
                await RollbackTransactionAsync();
                throw;
            }
            finally
            {
                if (_transaction != null)
                {
                    await _transaction.DisposeAsync();
                    _transaction = null;
                }
            }
        }

        /// <summary>
        /// Revierte la transacción actual
        /// </summary>
        public async Task RollbackTransactionAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        /// <summary>
        /// Libera los recursos utilizados
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                _transaction?.Dispose();
                _context?.Dispose();
            }
        }
    }
}
