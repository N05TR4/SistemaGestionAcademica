namespace SistemaGestiónAcadémica.Domain.Entities
{
    /// <summary>
    /// Clase que representa una asignatura o materia en el sistema
    /// Demuestra encapsulamiento y relaciones con otras entidades
    /// </summary>
    public class Asignatura
    {
        private string _codigo;
        private string _nombre;
        private int _creditos;
        private int _cupoMaximo;

        /// <summary>
        /// Identificador único de la asignatura
        /// </summary>
        public int Id { get; private set; }

        /// <summary>
        /// Código único de la asignatura (encapsulado)
        /// </summary>
        public string Codigo
        {
            get => _codigo;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El código no puede estar vacío");
                _codigo = value.Trim().ToUpper();
            }
        }

        /// <summary>
        /// Nombre de la asignatura (encapsulado)
        /// </summary>
        public string Nombre
        {
            get => _nombre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El nombre no puede estar vacío");
                _nombre = value.Trim();
            }
        }

        /// <summary>
        /// Descripción de la asignatura
        /// </summary>
        public string Descripcion { get; set; }

        /// <summary>
        /// Créditos académicos de la asignatura (encapsulado)
        /// </summary>
        public int Creditos
        {
            get => _creditos;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("Los créditos deben ser mayores a cero");
                _creditos = value;
            }
        }

        /// <summary>
        /// Horas semanales de la asignatura
        /// </summary>
        public int HorasSemanales { get; set; }

        /// <summary>
        /// Cupo máximo de estudiantes (encapsulado)
        /// </summary>
        public int CupoMaximo
        {
            get => _cupoMaximo;
            set
            {
                if (value <= 0)
                    throw new ArgumentException("El cupo máximo debe ser mayor a cero");
                _cupoMaximo = value;
            }
        }

        /// <summary>
        /// ID del profesor que imparte la asignatura
        /// </summary>
        public int? ProfesorId { get; set; }

        /// <summary>
        /// Profesor que imparte la asignatura (navegación)
        /// </summary>
        public virtual Profesor Profesor { get; set; }

        /// <summary>
        /// Semestre en el que se imparte la asignatura
        /// </summary>
        public string Semestre { get; set; }

        /// <summary>
        /// Año académico
        /// </summary>
        public int Año { get; set; }

        /// <summary>
        /// Indica si la asignatura está activa
        /// </summary>
        public bool Activa { get; set; }

        /// <summary>
        /// Colección de inscripciones a la asignatura
        /// </summary>
        public virtual ICollection<Inscripcion> Inscripciones { get; set; }

        /// <summary>
        /// Lista de asignaturas que son prerrequisitos
        /// </summary>
        public string Prerrequisitos { get; set; }

        public Asignatura()
        {
            Inscripciones = new List<Inscripcion>();
            Activa = true;
            Año = DateTime.UtcNow.Year;
        }

        /// <summary>
        /// Verifica si hay cupos disponibles en la asignatura
        /// Método encapsulado con lógica de negocio
        /// </summary>
        public bool TieneCuposDisponibles()
        {
            var inscritos = Inscripciones.Count(i => i.Activa);
            return inscritos < CupoMaximo;
        }

        /// <summary>
        /// Obtiene el número de cupos disponibles
        /// </summary>
        public int ObtenerCuposDisponibles()
        {
            var inscritos = Inscripciones.Count(i => i.Activa);
            return CupoMaximo - inscritos;
        }

        /// <summary>
        /// Obtiene el porcentaje de ocupación de la asignatura
        /// </summary>
        public decimal ObtenerPorcentajeOcupacion()
        {
            if (CupoMaximo == 0) return 0;

            var inscritos = Inscripciones.Count(i => i.Activa);
            return (decimal)inscritos / CupoMaximo * 100;
        }

        /// <summary>
        /// Propiedad helper para mostrar nombre con código en vistas
        /// </summary>
        public string NombreConCodigo => $"{Codigo} - {Nombre}";
    }
}
