using FluentAssertions;
using SistemaGestiónAcadémica.Application.Factories;
using SistemaGestiónAcadémica.Domain.Entities;
using SistemaGestiónAcadémica.Domain.Factories;
using Xunit;

namespace SistemaGestiónAcadémica.Tests.Factories
{
    /// <summary>
    /// Pruebas unitarias para InscripcionFactory
    /// Valida el patrón Factory Method implementado
    /// </summary>
    public class InscripcionFactoryTests
    {
        private readonly IInscripcionFactory _factory;

        public InscripcionFactoryTests()
        {
            _factory = new InscripcionFactory();
        }

        [Fact]
        public void CreateInscripcion_DebeCrearInscripcionConDatosCorrectos()
        {
            // Arrange
            int estudianteId = 1;
            int asignaturaId = 2;
            string observaciones = "Prueba de inscripción";

            // Act
            var inscripcion = _factory.CreateInscripcion(estudianteId, asignaturaId, observaciones);

            // Assert
            inscripcion.Should().NotBeNull();
            inscripcion.EstudianteId.Should().Be(estudianteId);
            inscripcion.AsignaturaId.Should().Be(asignaturaId);
            inscripcion.Observaciones.Should().Be(observaciones);
        }

        [Fact]
        public void CreateInscripcion_DebeCrearEnEstadoPendiente()
        {
            // Arrange - Act
            var inscripcion = _factory.CreateInscripcion(1, 2, "Test");

            // Assert
            inscripcion.Estado.Should().Be(EstadoInscripcion.Pendiente);
        }

        [Fact]
        public void CreateInscripcion_DebeEstarActiva()
        {
            // Arrange - Act
            var inscripcion = _factory.CreateInscripcion(1, 2, "Test");

            // Assert
            inscripcion.Activa.Should().BeTrue();
        }

        [Fact]
        public void CreateInscripcion_DebeTenerFechaDeInscripcion()
        {
            // Arrange
            var antes = DateTime.UtcNow.AddSeconds(-1);

            // Act
            var inscripcion = _factory.CreateInscripcion(1, 2, "Test");
            var despues = DateTime.UtcNow.AddSeconds(1);

            // Assert
            inscripcion.FechaInscripcion.Should().BeAfter(antes);
            inscripcion.FechaInscripcion.Should().BeBefore(despues);
        }

        [Fact]
        public void CreateInscripcion_SinObservaciones_DebePermitirNull()
        {
            // Arrange - Act
            var inscripcion = _factory.CreateInscripcion(1, 2, null);

            // Assert
            inscripcion.Should().NotBeNull();
            inscripcion.Observaciones.Should().BeNull();
        }

        [Theory]
        [InlineData(EstadoInscripcion.Pendiente)]
        [InlineData(EstadoInscripcion.Aprobada)]
        [InlineData(EstadoInscripcion.Rechazada)]
        [InlineData(EstadoInscripcion.Cancelada)]
        public void CreateInscripcionConEstado_DebeCrearConEstadoEspecificado(EstadoInscripcion estado)
        {
            // Arrange - Act
            var inscripcion = _factory.CreateInscripcionConEstado(1, 2, estado, "Test estado");

            // Assert
            inscripcion.Should().NotBeNull();
            inscripcion.Estado.Should().Be(estado);
        }

        [Fact]
        public void CreateInscripcionConEstado_EstadoAprobada_DebeAplicarTransicion()
        {
            // Arrange - Act
            var inscripcion = _factory.CreateInscripcionConEstado(
                1, 2, EstadoInscripcion.Aprobada, "Aprobada desde creación");

            // Assert
            inscripcion.Estado.Should().Be(EstadoInscripcion.Aprobada);
            inscripcion.FechaActualizacion.Should().NotBeNull();
        }

        [Fact]
        public void CreateInscripcionPrueba_DebeCrearInscripcionDeTest()
        {
            // Arrange - Act
            var inscripcion = _factory.CreateInscripcionPrueba();

            // Assert
            inscripcion.Should().NotBeNull();
            inscripcion.EstudianteId.Should().Be(1);
            inscripcion.AsignaturaId.Should().Be(1);
            inscripcion.Observaciones.Should().Contain("prueba");
        }

        [Fact]
        public void CreateInscripcion_DeberiaCrearInstanciasIndependientes()
        {
            // Arrange - Act
            var inscripcion1 = _factory.CreateInscripcion(1, 2, "Primera");
            var inscripcion2 = _factory.CreateInscripcion(1, 2, "Segunda");

            // Assert
            inscripcion1.Should().NotBeSameAs(inscripcion2);
            inscripcion1.Observaciones.Should().NotBe(inscripcion2.Observaciones);
        }
    }
}
