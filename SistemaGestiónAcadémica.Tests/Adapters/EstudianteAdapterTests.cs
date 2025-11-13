using FluentAssertions;
using SistemaGestiónAcadémica.Application.Adapters;
using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Domain.Entities;
using Xunit;

namespace SistemaGestiónAcadémica.Tests.Adapters
{
    /// <summary>
    /// Pruebas unitarias para EstudianteAdapter
    /// Valida el patrón Adapter implementado
    /// </summary>
    public class EstudianteAdapterTests
    {
        private readonly IEntityToDtoAdapter<Estudiante, EstudianteDto> _adapter;

        public EstudianteAdapterTests()
        {
            _adapter = new EstudianteAdapter();
        }

        [Fact]
        public void Adapt_ConEstudianteValido_DebeMapeaTodosLosCampos()
        {
            // Arrange
            var estudiante = new Estudiante
            {
                Nombre = "Juan",
                Apellido = "Pérez",
                Email = "juan@test.com",
                Matricula = "EST001",
                Carrera = "Ingeniería en Sistemas",
                Semestre = 5
            };

            // Act
            var dto = _adapter.Adapt(estudiante);

            // Assert
            dto.Should().NotBeNull();
            dto.Matricula.Should().Be("EST001");
            dto.NombreCompleto.Should().Contain("Juan");
            dto.NombreCompleto.Should().Contain("Pérez");
            dto.Carrera.Should().Be("Ingeniería en Sistemas");
            dto.Semestre.Should().Be(5);
        }

        [Fact]
        public void Adapt_ConEstudianteNull_DebeRetornarNull()
        {
            // Arrange
            Estudiante estudiante = null;

            // Act
            var dto = _adapter.Adapt(estudiante);

            // Assert
            dto.Should().BeNull();
        }

        [Fact]
        public void Adapt_ConColeccionVacia_DebeRetornarColeccionVacia()
        {
            // Arrange
            var estudiantes = new List<Estudiante>();

            // Act
            var dtos = _adapter.Adapt(estudiantes);

            // Assert
            dtos.Should().NotBeNull();
            dtos.Should().BeEmpty();
        }

        [Fact]
        public void Adapt_ConColeccionConDatos_DebeMapeaTodos()
        {
            // Arrange
            var estudiantes = new List<Estudiante>
            {
                new Estudiante { Nombre = "Juan", Apellido = "Pérez", Email = "juan@test.com", Matricula = "E001", Carrera = "Sistemas", Semestre = 1 },
                new Estudiante { Nombre = "María", Apellido = "García", Email = "maria@test.com", Matricula = "E002", Carrera = "Civil", Semestre = 2 },
                new Estudiante { Nombre = "Pedro", Apellido = "López", Email = "pedro@test.com", Matricula = "E003", Carrera = "Industrial", Semestre = 3 }
            };

            // Act
            var dtos = _adapter.Adapt(estudiantes).ToList();

            // Assert
            dtos.Should().HaveCount(3);
            dtos[0].Matricula.Should().Be("E001");
            dtos[1].Matricula.Should().Be("E002");
            dtos[2].Matricula.Should().Be("E003");
        }

        [Fact]
        public void Adapt_ConColeccionNull_DebeRetornarColeccionVacia()
        {
            // Arrange
            List<Estudiante> estudiantes = null;

            // Act
            var dtos = _adapter.Adapt(estudiantes);

            // Assert
            dtos.Should().NotBeNull();
            dtos.Should().BeEmpty();
        }
    }
}
