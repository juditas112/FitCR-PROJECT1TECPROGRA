namespace FitCRController.Abstractions
{
    /// <summary>Interfaz del patrón Strategy para las insignias de la vergüenza. Cada insignia implementa su propia forma de escoger a los usuarios que la reciben. BadgeController es el contexto y solo habla con esta interfaz, así que una insignia nueva solo necesita una clase nueva.</summary>
    public interface IShameBadgeStrategy
    {
        /// <summary>Nombre de la insignia de la vergüenza que da esta estrategia.</summary>
        public string BadgeName { get; }

        /// <summary>Busca los usuarios que deberían tener la insignia en este momento.</summary>
        /// <param name="informationService">Servicio con los datos para decidir quién recibe la insignia.</param>
        /// <returns>Los identificadores de los usuarios que merecen la insignia.</returns>
        public IEnumerable<string> GetUserIds(InformationService informationService);
    }
}
