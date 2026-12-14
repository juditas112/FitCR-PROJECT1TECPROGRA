using FitCRController.Abstractions;

namespace FitCRTests.Helpers
{
    /// <summary>Manejador de datos para las pruebas. Guarda las listas en memoria en vez de usar archivos, así las pruebas no tocan los csv reales y siempre empiezan con los mismos datos.</summary>
    public class InMemoryDataHandler : IDataHandler
    {
        private readonly Dictionary<Type, object> tables = new Dictionary<Type, object>();

        /// <summary>Errores de lectura. En memoria nunca hay, pero la interfaz lo pide.</summary>
        public List<string> Errors { get; } = new List<string>();

        /// <summary>Cantidad de veces que un controlador guardó datos. Sirve para comprobar que una operación sí guardó.</summary>
        public int SaveCount { get; private set; }

        /// <summary>Deja datos listos para que un controlador los cargue al crearse.</summary>
        /// <typeparam name="T">Tipo de dato, por ejemplo BasicUser.</typeparam>
        /// <param name="items">Elementos que se guardan como si vinieran del archivo.</param>
        public void Seed<T>(IEnumerable<T> items)
        {
            this.tables[typeof(T)] = items.ToList();
        }

        /// <summary>Guarda la lista en memoria.</summary>
        /// <typeparam name="T">Tipo de dato.</typeparam>
        /// <param name="filename">Se ignora, solo existe porque lo pide la interfaz.</param>
        /// <param name="data">Lista que se guarda.</param>
        /// <returns>Siempre true.</returns>
        public bool SaveData<T>(string filename, List<T> data)
        {
            this.tables[typeof(T)] = data.ToList();
            this.SaveCount++;
            return true;
        }

        /// <summary>Devuelve una copia de la lista guardada, o una lista vacía si no hay datos de ese tipo.</summary>
        /// <typeparam name="T">Tipo de dato.</typeparam>
        /// <param name="filename">Se ignora, solo existe porque lo pide la interfaz.</param>
        /// <returns>La lista de datos.</returns>
        public List<T> LoadData<T>(string filename)
        {
            return this.tables.TryGetValue(typeof(T), out var table) ? ((List<T>)table).ToList() : new List<T>();
        }
    }
}
