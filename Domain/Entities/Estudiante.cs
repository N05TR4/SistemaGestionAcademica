namespace SistemaGestiónAcadémica.Domain.Entities
{
    /// <summary>
    /// Clase que representa un estudiante en el sistema
    /// Hereda de Persona y agrega funcionalidad específica para estudiantes
    /// </summary>
    public class Estudiante : Persona
    {
        private string _matricula;

        /// <summary>
        /// Matrícula única del estudiante (encapsulada)
        /// </summary>
        public string Matricula
        {
            get => _matricula;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("La matrícula no puede estar vacía");
                _matricula = value.Trim().ToUpper();
            }
        }

        /// <summary>
        /// Carrera o programa académico del estudiante
        /// </summary>
        public string Carrera { get; set; }

        /// <summary>
        /// Semestre actual del estudiante
        /// </summary>
        public int Semestre { get; set; }

        /// <summary>
        /// Promedio acumulado del estudiante
        /// </summary>
        public decimal PromedioAcumulado { get; set; }

        /// <summary>
        /// Créditos acumulados por el estudiante
        /// </summary>
        public int CreditosAcumulados { get; set; }

        /// <summary>
        /// Colección de inscripciones del estudiante
        /// </summary>
        public virtual ICollection<Inscripcion> Inscripciones { get; set; }

        public Estudiante()
        {
            Inscripciones = new List<Inscripcion>();
            PromedioAcumulado = 0;
            CreditosAcumulados = 0;
            Semestre = 1;
        }

        /// <summary>
        /// Implementación del método abstracto de la clase base
        /// </summary>
        public override string ObtenerRol()
        {
            return "Estudiante";
        }

        /// <summary>
        /// Sobrescribe el método para incluir la matrícula
        /// </summary>
        public override string ObtenerNombreCompleto()
        {
            return $"{base.ObtenerNombreCompleto()} ({Matricula})";
        }

        /// <summary>
        /// Propiedad helper para mostrar nombre completo con matrícula en vistas
        /// </summary>
        public string NombreCompletoConMatricula => $"{NombreCompleto} - {Matricula}";

        /// <summary>
        /// Actualiza el promedio acumulado del estudiante
        /// Método encapsulado que controla la lógica de negocio
        /// </summary>
        public void ActualizarPromedio(decimal nuevoPromedio)
        {
            if (nuevoPromedio < 0 || nuevoPromedio > 10)
                throw new ArgumentException("El promedio debe estar entre 0 y 10");

            PromedioAcumulado = nuevoPromedio;
        }

        /// <summary>
        /// Agrega créditos acumulados al estudiante
        /// </summary>
        public void AgregarCreditos(int creditos)
        {
            if (creditos < 0)
                throw new ArgumentException("Los créditos no pueden ser negativos");

            CreditosAcumulados += creditos;
        }

        /// <summary>
        /// Verifica si el estudiante puede inscribirse en más asignaturas
        /// Lógica de negocio encapsulada
        /// </summary>
        public bool PuedeInscribirse(int creditosMaximos = 24)
        {
            var creditosActuales = Inscripciones
                .Where(i => i.Activa)
                .Sum(i => i.Asignatura.Creditos);

            return creditosActuales < creditosMaximos;
        }
    }
}
