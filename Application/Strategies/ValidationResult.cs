namespace SistemaGestiónAcadémica.Application.Strategies
{
    /// <summary>
    /// Representa el resultado de una validación
    /// Encapsula el éxito/fallo y el mensaje de error
    ///
    /// VENTAJAS:
    /// ✅ Tipado fuerte: Mejor que usar tuplas o diccionarios
    /// ✅ Inmutable: Los resultados no pueden modificarse una vez creados
    /// ✅ Expresivo: Código más legible con IsValid en lugar de bool
    /// </summary>
    public class ValidationResult
    {
        /// <summary>
        /// Indica si la validación fue exitosa
        /// </summary>
        public bool IsValid { get; }

        /// <summary>
        /// Mensaje de error (si la validación falló)
        /// </summary>
        public string ErrorMessage { get; }

        /// <summary>
        /// Constructor privado para forzar uso de métodos factory
        /// </summary>
        private ValidationResult(bool isValid, string errorMessage)
        {
            IsValid = isValid;
            ErrorMessage = errorMessage;
        }

        /// <summary>
        /// Factory method para crear un resultado exitoso
        /// </summary>
        public static ValidationResult Success()
        {
            return new ValidationResult(true, string.Empty);
        }

        /// <summary>
        /// Factory method para crear un resultado fallido
        /// </summary>
        public static ValidationResult Failure(string errorMessage)
        {
            if (string.IsNullOrWhiteSpace(errorMessage))
                throw new ArgumentException("El mensaje de error no puede estar vacío");

            return new ValidationResult(false, errorMessage);
        }
    }
}
