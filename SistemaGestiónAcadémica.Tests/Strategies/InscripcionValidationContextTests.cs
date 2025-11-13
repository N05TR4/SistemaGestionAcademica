using FluentAssertions;
using Moq;
using SistemaGestiónAcadémica.Application.DTOs;
using SistemaGestiónAcadémica.Application.Strategies;
using SistemaGestiónAcadémica.Domain.Interfaces;
using Xunit;

namespace SistemaGestiónAcadémica.Tests.Strategies
{
    /// <summary>
    /// Pruebas unitarias para InscripcionValidationContext
    /// Valida el coordinador del patrón Strategy
    /// </summary>
    public class InscripcionValidationContextTests
    {
        private readonly Mock<IUnitOfWork> _unitOfWorkMock;

        public InscripcionValidationContextTests()
        {
            _unitOfWorkMock = new Mock<IUnitOfWork>();
        }

        [Fact]
        public async Task ValidateAllAsync_TodasLasValidacionesPasan_DebeRetornarSuccess()
        {
            // Arrange
            var strategy1 = new Mock<IInscripcionValidationStrategy>();
            var strategy2 = new Mock<IInscripcionValidationStrategy>();

            strategy1.Setup(s => s.ValidationName).Returns("Strategy 1");
            strategy2.Setup(s => s.ValidationName).Returns("Strategy 2");

            strategy1.Setup(s => s.ValidateAsync(It.IsAny<InscripcionRequestDto>(), It.IsAny<IUnitOfWork>()))
                     .ReturnsAsync(ValidationResult.Success());

            strategy2.Setup(s => s.ValidateAsync(It.IsAny<InscripcionRequestDto>(), It.IsAny<IUnitOfWork>()))
                     .ReturnsAsync(ValidationResult.Success());

            var strategies = new List<IInscripcionValidationStrategy> { strategy1.Object, strategy2.Object };
            var context = new InscripcionValidationContext(strategies);

            var request = new InscripcionRequestDto { EstudianteId = 1, AsignaturaId = 1 };

            // Act
            var result = await context.ValidateAllAsync(request, _unitOfWorkMock.Object);

            // Assert
            result.Should().NotBeNull();
            result.IsValid.Should().BeTrue();

            // Verifica que ambas estrategias fueron llamadas
            strategy1.Verify(s => s.ValidateAsync(request, _unitOfWorkMock.Object), Times.Once);
            strategy2.Verify(s => s.ValidateAsync(request, _unitOfWorkMock.Object), Times.Once);
        }

        [Fact]
        public async Task ValidateAllAsync_PrimeraValidacionFalla_DebeDetenerseYRetornarFailure()
        {
            // Arrange
            var strategy1 = new Mock<IInscripcionValidationStrategy>();
            var strategy2 = new Mock<IInscripcionValidationStrategy>();

            strategy1.Setup(s => s.ValidationName).Returns("Strategy 1");
            strategy2.Setup(s => s.ValidationName).Returns("Strategy 2");

            // Primera validación FALLA
            strategy1.Setup(s => s.ValidateAsync(It.IsAny<InscripcionRequestDto>(), It.IsAny<IUnitOfWork>()))
                     .ReturnsAsync(ValidationResult.Failure("Error en validación 1"));

            // Segunda validación SUCCESS (no debería ejecutarse)
            strategy2.Setup(s => s.ValidateAsync(It.IsAny<InscripcionRequestDto>(), It.IsAny<IUnitOfWork>()))
                     .ReturnsAsync(ValidationResult.Success());

            var strategies = new List<IInscripcionValidationStrategy> { strategy1.Object, strategy2.Object };
            var context = new InscripcionValidationContext(strategies);

            var request = new InscripcionRequestDto { EstudianteId = 1, AsignaturaId = 1 };

            // Act
            var result = await context.ValidateAllAsync(request, _unitOfWorkMock.Object);

            // Assert
            result.Should().NotBeNull();
            result.IsValid.Should().BeFalse();
            result.ErrorMessage.Should().Be("Error en validación 1");

            // ✅ Fail-Fast: La segunda estrategia NO debe ejecutarse
            strategy1.Verify(s => s.ValidateAsync(request, _unitOfWorkMock.Object), Times.Once);
            strategy2.Verify(s => s.ValidateAsync(request, _unitOfWorkMock.Object), Times.Never);
        }

        [Fact]
        public async Task ValidateAllWithAllErrorsAsync_DebeEjecutarTodasLasEstrategias()
        {
            // Arrange
            var strategy1 = new Mock<IInscripcionValidationStrategy>();
            var strategy2 = new Mock<IInscripcionValidationStrategy>();
            var strategy3 = new Mock<IInscripcionValidationStrategy>();

            strategy1.Setup(s => s.ValidationName).Returns("Strategy 1");
            strategy2.Setup(s => s.ValidationName).Returns("Strategy 2");
            strategy3.Setup(s => s.ValidationName).Returns("Strategy 3");

            strategy1.Setup(s => s.ValidateAsync(It.IsAny<InscripcionRequestDto>(), It.IsAny<IUnitOfWork>()))
                     .ReturnsAsync(ValidationResult.Failure("Error 1"));

            strategy2.Setup(s => s.ValidateAsync(It.IsAny<InscripcionRequestDto>(), It.IsAny<IUnitOfWork>()))
                     .ReturnsAsync(ValidationResult.Success());

            strategy3.Setup(s => s.ValidateAsync(It.IsAny<InscripcionRequestDto>(), It.IsAny<IUnitOfWork>()))
                     .ReturnsAsync(ValidationResult.Failure("Error 3"));

            var strategies = new List<IInscripcionValidationStrategy> { strategy1.Object, strategy2.Object, strategy3.Object };
            var context = new InscripcionValidationContext(strategies);

            var request = new InscripcionRequestDto { EstudianteId = 1, AsignaturaId = 1 };

            // Act
            var results = await context.ValidateAllWithAllErrorsAsync(request, _unitOfWorkMock.Object);
            var resultsList = results.ToList();

            // Assert
            resultsList.Should().HaveCount(3);
            resultsList[0].IsValid.Should().BeFalse();
            resultsList[1].IsValid.Should().BeTrue();
            resultsList[2].IsValid.Should().BeFalse();

            // ✅ Todas las estrategias deben ejecutarse
            strategy1.Verify(s => s.ValidateAsync(request, _unitOfWorkMock.Object), Times.Once);
            strategy2.Verify(s => s.ValidateAsync(request, _unitOfWorkMock.Object), Times.Once);
            strategy3.Verify(s => s.ValidateAsync(request, _unitOfWorkMock.Object), Times.Once);
        }

        [Fact]
        public void GetRegisteredStrategies_DebeRetornarNombresDeEstrategias()
        {
            // Arrange
            var strategy1 = new Mock<IInscripcionValidationStrategy>();
            var strategy2 = new Mock<IInscripcionValidationStrategy>();

            strategy1.Setup(s => s.ValidationName).Returns("Validación 1");
            strategy2.Setup(s => s.ValidationName).Returns("Validación 2");

            var strategies = new List<IInscripcionValidationStrategy> { strategy1.Object, strategy2.Object };
            var context = new InscripcionValidationContext(strategies);

            // Act
            var names = context.GetRegisteredStrategies().ToList();

            // Assert
            names.Should().HaveCount(2);
            names.Should().Contain("Validación 1");
            names.Should().Contain("Validación 2");
        }

        [Fact]
        public void Constructor_ConStrategiasNull_DebeLanzarException()
        {
            // Arrange - Act - Assert
            Action act = () => new InscripcionValidationContext(null);

            act.Should().Throw<ArgumentNullException>()
               .WithParameterName("strategies");
        }
    }
}
