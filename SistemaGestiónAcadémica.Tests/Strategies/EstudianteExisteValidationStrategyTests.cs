using FluentAssertions;
using Moq;
using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Application.Strategies;
using SistemaGestiónAcadémica.Domain.Entities;
using SistemaGestiónAcadémica.Domain.Interfaces;
using Xunit;

namespace SistemaGestiónAcadémica.Tests.Strategies
{
    /// <summary>
    /// Pruebas unitarias para EstudianteExisteValidationStrategy
    /// Valida el patrón Strategy implementado
    /// </summary>
    public class EstudianteExisteValidationStrategyTests
    {
        private readonly IInscripcionValidationStrategy _strategy;
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;
        private readonly Mock<IEstudianteRepository> _estudianteRepoMock;

        public EstudianteExisteValidationStrategyTests()
        {
            _strategy = new EstudianteExisteValidationStrategy();
            _unitOfWorkMock = new Mock<IUnitOfWork>();
            _estudianteRepoMock = new Mock<IEstudianteRepository>();

            _unitOfWorkMock.Setup(u => u.Estudiantes).Returns(_estudianteRepoMock.Object);
        }

        [Fact]
        public async Task ValidateAsync_ConEstudianteValido_DebeRetornarSuccess()
        {
            // Arrange
            var request = new InscripcionRequestDto { EstudianteId = 1, AsignaturaId = 1 };
            var estudiante = new Estudiante
            {
                Nombre = "Juan",
                Apellido = "Pérez",
                Email = "juan@test.com",
                Matricula = "E001",
                Carrera = "Sistemas",
                Semestre = 1,
                Activo = true
            };

            _estudianteRepoMock
                .Setup(r => r.GetWithInscripcionesAsync(1))
                .ReturnsAsync(estudiante);

            // Act
            var result = await _strategy.ValidateAsync(request, _unitOfWorkMock.Object);

            // Assert
            result.Should().NotBeNull();
            result.IsValid.Should().BeTrue();
        }

        [Fact]
        public async Task ValidateAsync_ConEstudianteNull_DebeRetornarFailure()
        {
            // Arrange
            var request = new InscripcionRequestDto { EstudianteId = 999, AsignaturaId = 1 };

            _estudianteRepoMock
                .Setup(r => r.GetWithInscripcionesAsync(999))
                .ReturnsAsync((Estudiante)null);

            // Act
            var result = await _strategy.ValidateAsync(request, _unitOfWorkMock.Object);

            // Assert
            result.Should().NotBeNull();
            result.IsValid.Should().BeFalse();
            result.ErrorMessage.Should().Contain("no existe");
        }

        [Fact]
        public async Task ValidateAsync_ConEstudianteInactivo_DebeRetornarFailure()
        {
            // Arrange
            var request = new InscripcionRequestDto { EstudianteId = 1, AsignaturaId = 1 };
            var estudiante = new Estudiante
            {
                Nombre = "Juan",
                Apellido = "Pérez",
                Email = "juan@test.com",
                Matricula = "E001",
                Carrera = "Sistemas",
                Semestre = 1,
                Activo = false // ⚠️ Inactivo
            };

            _estudianteRepoMock
                .Setup(r => r.GetWithInscripcionesAsync(1))
                .ReturnsAsync(estudiante);

            // Act
            var result = await _strategy.ValidateAsync(request, _unitOfWorkMock.Object);

            // Assert
            result.Should().NotBeNull();
            result.IsValid.Should().BeFalse();
            result.ErrorMessage.Should().Contain("no está activo");
        }

        [Fact]
        public void ValidationName_DebeRetornarNombreDescriptivo()
        {
            // Arrange - Act
            var name = _strategy.ValidationName;

            // Assert
            name.Should().NotBeNullOrEmpty();
            name.Should().Contain("Estudiante");
        }
    }
}
