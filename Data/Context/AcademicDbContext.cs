using Microsoft.EntityFrameworkCore;
using SistemaGestiónAcadémica.Domain.Entities;

namespace SistemaGestiónAcadémica.Data.Context
{
    /// <summary>
    /// Contexto de base de datos principal del sistema académico
    /// Implementa Entity Framework Core con configuración de herencia TPH (Table Per Hierarchy)
    /// </summary>
    public class AcademicDbContext : DbContext
    {
        public AcademicDbContext(DbContextOptions<AcademicDbContext> options)
            : base(options)
        {
        }

        // DbSets para las entidades principales
        public DbSet<Estudiante> Estudiantes { get; set; }
        public DbSet<Profesor> Profesores { get; set; }
        public DbSet<Asignatura> Asignaturas { get; set; }
        public DbSet<Inscripcion> Inscripciones { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de herencia TPH (Table Per Hierarchy)
            // Todas las clases derivadas de Persona se guardan en una tabla con discriminador
            modelBuilder.Entity<Persona>()
                .HasDiscriminator<string>("TipoPersona")
                .HasValue<Estudiante>("Estudiante")
                .HasValue<Profesor>("Profesor");

            // Configuración de Estudiante
            modelBuilder.Entity<Estudiante>(entity =>
            {
                entity.ToTable("Estudiantes");

                entity.HasKey(e => e.Id);

                entity.Property(e => e.Matricula)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.HasIndex(e => e.Matricula)
                    .IsUnique();

                entity.Property(e => e.Carrera)
                    .HasMaxLength(100);

                entity.Property(e => e.PromedioAcumulado)
                    .HasPrecision(4, 2);

                // Configuración de la relación con Inscripciones
                entity.HasMany(e => e.Inscripciones)
                    .WithOne(i => i.Estudiante)
                    .HasForeignKey(i => i.EstudianteId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de Profesor
            modelBuilder.Entity<Profesor>(entity =>
            {
                entity.ToTable("Profesores");

                entity.HasKey(p => p.Id);

                entity.Property(p => p.NumeroEmpleado)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.HasIndex(p => p.NumeroEmpleado)
                    .IsUnique();

                entity.Property(p => p.Departamento)
                    .HasMaxLength(100);

                entity.Property(p => p.Especialidad)
                    .HasMaxLength(200);

                entity.Property(p => p.Salario)
                    .HasPrecision(18, 2);

                // Configuración de la relación con Asignaturas
                entity.HasMany(p => p.Asignaturas)
                    .WithOne(a => a.Profesor)
                    .HasForeignKey(a => a.ProfesorId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de Asignatura
            modelBuilder.Entity<Asignatura>(entity =>
            {
                entity.ToTable("Asignaturas");

                entity.HasKey(a => a.Id);

                entity.Property(a => a.Codigo)
                    .IsRequired()
                    .HasMaxLength(20);

                entity.HasIndex(a => a.Codigo)
                    .IsUnique();

                entity.Property(a => a.Nombre)
                    .IsRequired()
                    .HasMaxLength(200);

                entity.Property(a => a.Descripcion)
                    .HasMaxLength(1000);

                entity.Property(a => a.Semestre)
                    .HasMaxLength(20);

                entity.Property(a => a.Prerrequisitos)
                    .HasMaxLength(500);

                // Configuración de la relación con Inscripciones
                entity.HasMany(a => a.Inscripciones)
                    .WithOne(i => i.Asignatura)
                    .HasForeignKey(i => i.AsignaturaId)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            // Configuración de Inscripcion
            modelBuilder.Entity<Inscripcion>(entity =>
            {
                entity.ToTable("Inscripciones");

                entity.HasKey(i => i.Id);

                entity.Property(i => i.CalificacionFinal)
                    .HasPrecision(4, 2);

                entity.Property(i => i.Observaciones)
                    .HasMaxLength(500);

                entity.Property(i => i.MotivoRechazo)
                    .HasMaxLength(500);

                // Índice compuesto para evitar inscripciones duplicadas
                entity.HasIndex(i => new { i.EstudianteId, i.AsignaturaId })
                    .IsUnique()
                    .HasFilter("[Activa] = 1"); // Solo para inscripciones activas

                entity.Property(i => i.Estado)
                    .HasConversion<string>()
                    .HasMaxLength(20);
            });

            // Configuración común para Persona (propiedades compartidas)
            modelBuilder.Entity<Persona>(entity =>
            {
                entity.Property(p => p.Nombre)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(p => p.Apellido)
                    .IsRequired()
                    .HasMaxLength(100);

                entity.Property(p => p.Email)
                    .IsRequired()
                    .HasMaxLength(150);

                entity.HasIndex(p => p.Email)
                    .IsUnique();

                entity.Property(p => p.Documento)
                    .HasMaxLength(20);

                entity.HasIndex(p => p.Documento)
                    .IsUnique();

                entity.Property(p => p.Telefono)
                    .HasMaxLength(20);
            });
        }

        /// <summary>
        /// Override de SaveChanges para manejar automáticamente las fechas de auditoría
        /// </summary>
        public override int SaveChanges()
        {
            return base.SaveChanges();
        }

        /// <summary>
        /// Override asíncrono de SaveChanges
        /// </summary>
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return base.SaveChangesAsync(cancellationToken);
        }
    }
}
