namespace FitCRController
{
    /// <summary>Genera los identificadores de los elementos nuevos, por ejemplo U046 después de U045.</summary>
    public static class IdGenerator
    {
        /// <summary>Calcula el siguiente identificador a partir del número más alto que ya existe.</summary>
        /// <param name="prefix">Letras con las que empieza el identificador, por ejemplo U.</param>
        /// <param name="existingIds">Identificadores que ya existen.</param>
        /// <param name="digits">Cantidad de dígitos del número, rellenando con ceros.</param>
        /// <returns>El nuevo identificador.</returns>
        public static string Next(string prefix, IEnumerable<string> existingIds, int digits)
        {
            var max = existingIds
                .Where(id => id.StartsWith(prefix, StringComparison.Ordinal))
                .Select(id => int.TryParse(id.AsSpan(prefix.Length), out var number) ? number : 0)
                .DefaultIfEmpty(0)
                .Max();

            return prefix + (max + 1).ToString("D" + digits, System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
