using FluentAssertions;
using SistemaGestiónAcadémica.Domain.Entities;
using Xunit;

namespace SistemaGestiónAcadémica.Tests.Entities
{
    /// <summary>
    /// Pruebas unitarias para la entidad Inscripcion
    /// Valida el encapsulamiento y reglas de negocio
    /// </summary>
    public class InscripcionTests
    {
        [Fact]
        public void Constructor_DebeInicializarEnEstadoPendiente()
        {
            // Arrange - Act
            var inscripcion = new Inscripcion();

            // Assert
            inscripcion.Estado.Should().Be(EstadoInscripcion.Pendiente);
            inscripcion.Activa.Should().BeTrue();
        }

        [Fact]
        public void Aprobar_DesdeEstadoPendiente_DebeCambiarAAprobada()
        {
            // Arrange
            var inscripcion = new Inscripcion();

            // Act
            inscripcion.Aprobar();

            // Assert
            inscripcion.Estado.Should().Be(EstadoInscripcion.Aprobada);
            inscripcion.FechaActualizacion.Should().NotBeNull();
        }

        [Fact]
        public void Aprobar_DesdeEstadoNoValid_DebeLanzarException()
        {
            // Arrange
            var inscripcion = new Inscripcion();
            inscripcion.Aprobar(); // Ya está aprobada

            // Act
            Action act = () => inscripcion.Aprobar(); // Intenta aprobar nuevamente

            // Assert
            act.Should().Throw<InvalidOperationException>()
               .WithMessage("*pendientes*");
        }

        [Fact]
        public void Rechazar_ConMotivo_DebeCambiarAEstadoRechazada()
        {
            // Arrange
            var inscripcion = new Inscripcion();
            string motivo = "No cumple requisitos";

            // Act
            inscripcion.Rechazar(motivo);

            // Assert
            inscripcion.Estado.Should().Be(EstadoInscripcion.Rechazada);
            inscripcion.MotivoRechazo.Should().Be(motivo);
            inscripcion.Activa.Should().BeFalse();
        }

        [Fact]
        public void Rechazar_SinMotivo_DebeLanzarException()
        {
            // Arrange
            var inscripcion = new Inscripcion();

            // Act
            Action act = () => inscripcion.Rechazar("");

            // Assert
            act.Should().Throw<ArgumentException>()
               .WithMessage("*motivo*");
        }

        [Fact]
        public void Cancelar_ConMotivo_DebeCambiarAEstadoCancelada()
        {
            // Arrange
            var inscripcion = new Inscripcion();
            inscripcion.Aprobar();
            string motivo = "Cambio de carrera";

            // Act
            inscripcion.Cancelar(motivo);

            // Assert
            inscripcion.Estado.Should().Be(EstadoInscripcion.Cancelada);
            inscripcion.MotivoRechazo.Should().Be(motivo);
            inscripcion.Activa.Should().BeFalse();
        }

        [Fact]
        public void Cancelar_InscripcionCompletada_DebeLanzarException()
        {
            // Arrange
            var inscripcion = new Inscripcion();
            inscripcion.Aprobar();
            inscripcion.EstablecerCalificacionFinal(8.5m);

            // Act
            Action act = () => inscripcion.Cancelar("Motivo");

            // Assert
            act.Should().Throw<InvalidOperationException>()
               .WithMessage("*completada*");
        }

        [Theory]
        [InlineData(0)]
        [InlineData(5.5)]
        [InlineData(6.0)]
        [InlineData(8.5)]
        [InlineData(10.0)]
        public void EstablecerCalificacionFinal_ConCalificacionValida_DebeEstablecer(decimal calificacion)
        {
            // Arrange
            var inscripcion = new Inscripcion();
            inscripcion.Aprobar();

            // Act
            inscripcion.EstablecerCalificacionFinal(calificacion);

            // Assert
            inscripcion.CalificacionFinal.Should().Be(calificacion);
            inscripcion.Estado.Should().Be(EstadoInscripcion.Completada);
        }

        [Theory]
        [InlineData(-1)]
        [InlineData(10.1)]
        [InlineData(15)]
        public void EstablecerCalificacionFinal_ConCalificacionInvalida_DebeLanzarException(decimal calificacionInvalida)
        {
            // Arrange
            var inscripcion = new Inscripcion();
            inscripcion.Aprobar();

            // Act
            Action act = () => inscripcion.EstablecerCalificacionFinal(calificacionInvalida);

            // Assert
            act.Should().Throw<ArgumentException>()
               .WithMessage("*entre 0 y 10*");
        }

        [Fact]
        public void EstablecerCalificacionFinal_SinEstarAprobada_DebeLanzarException()
        {
            // Arrange
            var inscripcion = new Inscripcion(); // Estado Pendiente

            // Act
            Action act = () => inscripcion.EstablecerCalificacionFinal(8.0m);

            // Assert
            act.Should().Throw<InvalidOperationException>()
               .WithMessage("*aprobada*");
        }

        [Theory]
        [InlineData(6.0, true)]
        [InlineData(7.5, true)]
        [InlineData(10.0, true)]
        [InlineData(5.9, false)]
        [InlineData(0, false)]
        public void EstaAprobada_ConDiferentesCalificaciones_DebeRetornarResultadoCorrecto(decimal calificacion, bool esperado)
        {
            // Arrange
            var inscripcion = new Inscripcion();
            inscripcion.Aprobar();
            inscripcion.EstablecerCalificacionFinal(calificacion);

            // Act
            var resultado = inscripcion.EstaAprobada();

            // Assert
            resultado.Should().Be(esperado);
        }

        [Fact]
        public void EstaAprobada_SinCalificacion_DebeRetornarFalse()
        {
            // Arrange
            var inscripcion = new Inscripcion();
            inscripcion.Aprobar();

            // Act
            var resultado = inscripcion.EstaAprobada();

            // Assert
            resultado.Should().BeFalse();
        }
    }
}
