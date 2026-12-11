namespace FitCRController
{
    /// <summary>Resumen del progreso de un usuario en un rango de fechas.</summary>
    public class ProgressSummary
    {
        /// <summary>Indica si hay suficientes mediciones para comparar.</summary>
        public bool HasEnoughData { get; set; }

        /// <summary>Cambio de peso en el rango, en kilogramos.</summary>
        public double WeightChange { get; set; }

        /// <summary>Cambio del porcentaje de grasa en el rango.</summary>
        public double BodyFatChange { get; set; }

        /// <summary>Cambio de masa muscular en el rango, en kilogramos.</summary>
        public double MuscleMassChange { get; set; }

        /// <summary>Cantidad de visitas al gimnasio en el rango.</summary>
        public int Visits { get; set; }

        /// <summary>Cantidad de metas cumplidas en el rango.</summary>
        public int GoalsAchieved { get; set; }
    }
}
