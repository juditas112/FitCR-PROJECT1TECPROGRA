using System.Globalization;

namespace FitCRController
{
    /// <summary>Convierte valores al formato de texto de los archivos csv, para escribir el formato en un solo lugar.</summary>
    public static class CsvFormat
    {
        /// <summary>Convierte una fecha al formato año-mes-día.</summary>
        /// <param name="date">Fecha a convertir.</param>
        /// <returns>El texto de la fecha.</returns>
        public static string Date(DateTime date)
        {
            return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
        }

        /// <summary>Convierte una fecha con hora al formato año-mes-día hora:minuto.</summary>
        /// <param name="dateTime">Fecha y hora a convertir.</param>
        /// <returns>El texto de la fecha y la hora.</returns>
        public static string DateAndTime(DateTime dateTime)
        {
            return dateTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        }

        /// <summary>Convierte un número decimal a texto sin depender de la configuración regional.</summary>
        /// <param name="value">Número a convertir.</param>
        /// <returns>El texto del número.</returns>
        public static string Number(double value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Convierte un número entero a texto sin depender de la configuración regional.</summary>
        /// <param name="value">Número a convertir.</param>
        /// <returns>El texto del número.</returns>
        public static string Number(int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        /// <summary>Convierte un valor de un enum al número que se guarda en el archivo.</summary>
        /// <param name="value">Valor del enum.</param>
        /// <returns>El número como texto.</returns>
        public static string Code<T>(T value)
            where T : Enum
        {
            return Convert.ToInt32(value, CultureInfo.InvariantCulture).ToString(CultureInfo.InvariantCulture);
        }
    }
}
