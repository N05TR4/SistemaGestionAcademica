namespace SistemaGestiónAcadémica.Application.DTOs
{
    /// <summary>
    /// DTO para solicitar una inscripción
    /// </summary>
    public class InscripcionRequestDto
    {
        public int EstudianteId { get; set; }
        public int AsignaturaId { get; set; }
        public string Observaciones { get; set; }
    }

    /// <summary>
    /// DTO de respuesta para inscripción
    /// </summary>
    public class InscripcionResponseDto
    {
        public int Id { get; set; }
        public bool Exitosa { get; set; }
        public string Mensaje { get; set; }
        public string EstadoInscripcion { get; set; }
        public DateTime FechaInscripcion { get; set; }
        public EstudianteDto Estudiante { get; set; }
        public AsignaturaDto Asignatura { get; set; }
    }

    /// <summary>
    /// DTO simplificado para Estudiante
    /// </summary>
    public class EstudianteDto
    {
        public int Id { get; set; }
        public string Matricula { get; set; }
        public string NombreCompleto { get; set; }
        public string Carrera { get; set; }
        public int Semestre { get; set; }
    }

    /// <summary>
    /// DTO simplificado para Asignatura
    /// </summary>
    public class AsignaturaDto
    {
        public int Id { get; set; }
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public int Creditos { get; set; }
        public int CuposDisponibles { get; set; }
        public string NombreProfesor { get; set; }
    }
}
