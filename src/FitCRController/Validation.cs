namespace FitCRController
{
    /// <summary>Validaciones que usan varios controladores. Cada método devuelve el mensaje de error, o null si el valor es válido.</summary>
    public static class Validation
    {
        /// <summary>Valida que el peso esté en un rango razonable.</summary>
        /// <param name="weight">Peso en kilogramos.</param>
        /// <returns>El mensaje de error, o null si es válido.</returns>
        public static string? WeightError(double weight)
        {
            return weight < 20 || weight > 300 ? "The weight must be between 20 and 300 kg." : null;
        }

        /// <summary>Valida que la estatura esté en un rango razonable.</summary>
        /// <param name="height">Estatura en metros.</param>
        /// <returns>El mensaje de error, o null si es válida.</returns>
        public static string? HeightError(double height)
        {
            return height < 1.0 || height > 2.5 ? "The height must be between 1.0 and 2.5 meters." : null;
        }

        /// <summary>Revisa si algún texto tiene una coma, porque rompería el formato del archivo csv.</summary>
        /// <param name="texts">Textos a revisar.</param>
        /// <returns>True si al menos un texto tiene coma.</returns>
        public static bool HasComma(params string[] texts)
        {
            return texts.Any(text => text.Contains(','));
        }
    }
}
