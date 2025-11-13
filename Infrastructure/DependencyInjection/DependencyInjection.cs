using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SistemaGestiónAcadémica.Application.Interfaces;
using SistemaGestiónAcadémica.Application.Services;
using SistemaGestiónAcadémica.Application.Factories;
using SistemaGestiónAcadémica.Application.Adapters;
using SistemaGestiónAcadémica.Application.Strategies;
using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Data.Context;
using SistemaGestiónAcadémica.Data.Repositories;
using SistemaGestiónAcadémica.Domain.Interfaces;
using SistemaGestiónAcadémica.Domain.Factories;
using SistemaGestiónAcadémica.Domain.Entities;

namespace SistemaGestiónAcadémica.Infrastructure.DependencyInjection
{
    /// <summary>
    /// Configuración de inyección de dependencias
    /// Registra todos los servicios, repositorios y contextos de la aplicación
    /// Implementa las mejores prácticas de separación de responsabilidades
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Registra la infraestructura de datos (DbContext, Repositorios, Unit of Work)
        /// </summary>
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Configuración del DbContext con SQL Server
            services.AddDbContext<AcademicDbContext>(options =>
                options.UseSqlServer(
                    configuration.GetConnectionString("DefaultConnection"),
                    sqlOptions =>
                    {
                        // Configuración adicional de SQL Server
                        sqlOptions.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(30),
                            errorNumbersToAdd: null);

                        sqlOptions.CommandTimeout(60);
                        sqlOptions.MigrationsAssembly(typeof(AcademicDbContext).Assembly.FullName);
                    })
                // Configuraciones adicionales para desarrollo
                .EnableSensitiveDataLogging() // Solo en desarrollo
                .EnableDetailedErrors()); // Solo en desarrollo

            // Registro de repositorios específicos
            services.AddScoped<IEstudianteRepository, EstudianteRepository>();
            services.AddScoped<IProfesorRepository, ProfesorRepository>();
            services.AddScoped<IAsignaturaRepository, AsignaturaRepository>();
            services.AddScoped<IInscripcionRepository, InscripcionRepository>();

            // Registro del Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }

        /// <summary>
        /// Registra los servicios de aplicación
        /// ✅ REFACTORIZADO: Incluye registro de 3 patrones de diseño
        /// </summary>
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services)
        {
            // ✅ PATRÓN CREACIONAL: Factory Method
            // Registro del factory para crear inscripciones
            services.AddScoped<IInscripcionFactory, InscripcionFactory>();

            // ✅ PATRÓN ESTRUCTURAL: Adapter
            // Registro de adapters para mapear entidades a DTOs
            services.AddScoped<IEntityToDtoAdapter<Estudiante, EstudianteDto>, EstudianteAdapter>();
            services.AddScoped<IEntityToDtoAdapter<Asignatura, AsignaturaDto>, AsignaturaAdapter>();
            services.AddScoped<InscripcionAdapter>();

            // ✅ PATRÓN DE COMPORTAMIENTO: Strategy
            // Registro de estrategias de validación para inscripciones
            // El orden de registro determina el orden de ejecución
            services.AddScoped<IInscripcionValidationStrategy, EstudianteExisteValidationStrategy>();
            services.AddScoped<IInscripcionValidationStrategy, AsignaturaExisteValidationStrategy>();
            services.AddScoped<IInscripcionValidationStrategy, DuplicadoValidationStrategy>();
            services.AddScoped<IInscripcionValidationStrategy, CuposDisponiblesValidationStrategy>();
            services.AddScoped<IInscripcionValidationStrategy, LimiteCreditosValidationStrategy>();

            // Registro del contexto de validación (orquestador de estrategias)
            services.AddScoped<InscripcionValidationContext>();

            // Registro de servicios de aplicación
            services.AddScoped<IInscripcionService, InscripcionService>();

            // Aquí se pueden agregar más servicios según se necesiten
            // services.AddScoped<IEstudianteService, EstudianteService>();
            // services.AddScoped<IProfesorService, ProfesorService>();
            // services.AddScoped<IAsignaturaService, AsignaturaService>();

            return services;
        }

        /// <summary>
        /// Configura todas las dependencias del sistema
        /// </summary>
        public static IServiceCollection AddSistemaAcademico(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Registrar infraestructura
            services.AddInfrastructure(configuration);

            // Registrar servicios de aplicación
            services.AddApplicationServices();

            // Configuración de CORS (si es necesario para API)
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll",
                    builder =>
                    {
                        builder.AllowAnyOrigin()
                               .AllowAnyMethod()
                               .AllowAnyHeader();
                    });
            });

            return services;
        }
    }
}
