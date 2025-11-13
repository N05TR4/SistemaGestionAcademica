namespace SistemaGestiónAcadémica.Domain.Entities
{
    /// <summary>
    /// Clase base abstracta que representa una persona en el sistema
    /// Demuestra el principio de herencia y encapsulamiento
    /// </summary>
    public abstract class Persona
    {
        // Encapsulamiento: propiedades privadas con acceso controlado
        private string _nombre;
        private string _apellido;
        private string _email;

        /// <summary>
        /// Identificador único de la persona
        /// </summary>
        public int Id { get; protected set; }

        /// <summary>
        /// Nombre de la persona (encapsulado con validación)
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
        /// Apellido de la persona (encapsulado con validación)
        /// </summary>
        public string Apellido
        {
            get => _apellido;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("El apellido no puede estar vacío");
                _apellido = value.Trim();
            }
        }

        /// <summary>
        /// Email de la persona (encapsulado con validación)
        /// </summary>
        public string Email
        {
            get => _email;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || !value.Contains("@"))
                    throw new ArgumentException("El email no es válido");
                _email = value.Trim().ToLower();
            }
        }

        /// <summary>
        /// Documento de identificación
        /// </summary>
        public string Documento { get; set; }

        /// <summary>
        /// Teléfono de contacto
        /// </summary>
        public string Telefono { get; set; }

        /// <summary>
        /// Fecha de registro en el sistema
        /// </summary>
        public DateTime FechaRegistro { get; set; }

        /// <summary>
        /// Indica si el registro está activo
        /// </summary>
        public bool Activo { get; set; }

        protected Persona()
        {
            FechaRegistro = DateTime.UtcNow;
            Activo = true;
        }

        /// <summary>
        /// Método virtual que permite obtener el nombre completo
        /// Puede ser sobrescrito por clases derivadas
        /// </summary>
        public virtual string ObtenerNombreCompleto()
        {
            return $"{Nombre} {Apellido}";
        }

        /// <summary>
        /// Propiedad helper para acceder al nombre completo (usado en vistas)
        /// </summary>
        public string NombreCompleto => ObtenerNombreCompleto();

        /// <summary>
        /// Método abstracto que debe ser implementado por las clases derivadas
        /// Define el rol de la persona en el sistema
        /// </summary>
        public abstract string ObtenerRol();
    }
}
