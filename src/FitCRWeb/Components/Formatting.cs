using System.Globalization;

namespace FitCRWeb.Components;

/// <summary>Funciones para escribir fechas y montos de la misma forma en todas las pantallas.</summary>
public static class Formatting
{
    private static readonly CultureInfo SpanishCulture = new CultureInfo("es-CR");

    /// <summary>Escribe un monto en colones, por ejemplo "₡25 000".</summary>
    /// <param name="amount">Monto en colones.</param>
    /// <returns>El monto con el símbolo de colón.</returns>
    public static string Colones(double amount)
    {
        return "₡" + amount.ToString("N0", SpanishCulture);
    }

    /// <summary>Escribe una fecha con el formato año-mes-día.</summary>
    /// <param name="date">Fecha a escribir.</param>
    /// <returns>La fecha como texto.</returns>
    public static string Date(DateTime date)
    {
        return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
