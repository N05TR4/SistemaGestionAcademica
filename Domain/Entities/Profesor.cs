namespace SistemaGestiónAcadémica.Domain.Entities
{
    /// <summary>
    /// Enumeración para los grados académicos del profesor
    /// </summary>
    public enum GradoAcademico
    {
        Licenciatura,
        Maestria,
        Doctorado,
        Posdoctorado
    }

    /// <summary>
    /// Clase que representa un profesor en el sistema
    /// Hereda de Persona y agrega funcionalidad específica para profesores
    /// </summary>
    public class Profesor : Persona
    {
        private string _numeroEmpleado;
        private decimal _salario;

        /// <summary>
        /// Número de empleado único del profesor (encapsulado)
        /// </summary>
        public string NumeroEmpleado
        {
            get => _numeroEmpleado;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El número de empleado no puede estar vacío");
                _numeroEmpleado = value.Trim().ToUpper();
            }
        }

        /// <summary>
        /// Departamento académico al que pertenece el profesor
        /// </summary>
        public string Departamento { get; set; }

        /// <summary>
        /// Grado académico del profesor
        /// </summary>
        public GradoAcademico GradoAcademico { get; set; }

        /// <summary>
        /// Especialidad o área de expertise del profesor
        /// </summary>
        public string Especialidad { get; set; }

        /// <summary>
        /// Salario del profesor (encapsulado)
        /// </summary>
        public decimal Salario
        {
            get => _salario;
            private set
            {
                if (value < 0)
                    throw new ArgumentException("El salario no puede ser negativo");
                _salario = value;
            }
        }

        /// <summary>
        /// Años de experiencia del profesor
        /// </summary>
        public int AñosExperiencia { get; set; }

        /// <summary>
        /// Colección de asignaturas que imparte el profesor
        /// </summary>
        public virtual ICollection<Asignatura> Asignaturas { get; set; }

        public Profesor()
        {
            Asignaturas = new List<Asignatura>();
            AñosExperiencia = 0;
        }

        /// <summary>
        /// Implementación del método abstracto de la clase base
        /// </summary>
        public override string ObtenerRol()
        {
            return "Profesor";
        }

        /// <summary>
        /// Sobrescribe el método para incluir el número de empleado
        /// </summary>
        public override string ObtenerNombreCompleto()
        {
            return $"{ObtenerTitulo()} {base.ObtenerNombreCompleto()} ({NumeroEmpleado})";
        }

        /// <summary>
        /// Obtiene el título académico basado en el grado
        /// </summary>
        private string ObtenerTitulo()
        {
            return GradoAcademico switch
            {
                GradoAcademico.Licenciatura => "Lic.",
                GradoAcademico.Maestria => "Mtro.",
                GradoAcademico.Doctorado => "Dr.",
                GradoAcademico.Posdoctorado => "Dr.",
                _ => ""
            };
        }

        /// <summary>
        /// Establece el salario del profesor
        /// Método controlado que aplica lógica de negocio
        /// </summary>
        public void EstablecerSalario(decimal nuevoSalario)
        {
            if (nuevoSalario < 0)
                throw new ArgumentException("El salario no puede ser negativo");

            Salario = nuevoSalario;
        }

        /// <summary>
        /// Verifica si el profesor puede impartir más asignaturas
        /// </summary>
        public bool PuedeImpartirAsignatura(int maximoAsignaturas = 4)
        {
            return Asignaturas.Count(a => a.Activa) < maximoAsignaturas;
        }

        /// <summary>
        /// Calcula la carga académica total del profesor
        /// </summary>
        public int CalcularCargaAcademica()
        {
            return Asignaturas
                .Where(a => a.Activa)
                .Sum(a => a.HorasSemanales);
        }
    }
}
