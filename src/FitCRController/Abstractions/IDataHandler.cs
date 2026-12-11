namespace FitCRController.Abstractions
{
    /// <summary>Interfaz de los manejadores de datos. Define lo que deben hacer las clases que cargan y guardan información, así el resto del sistema no depende de si se usa un archivo u otra cosa.</summary>
    public interface IDataHandler
    {
        /// <summary>Errores encontrados en la última carga, por ejemplo líneas dañadas.</summary>
        public List<string> Errors { get; }

        /// <summary>Guarda los datos.</summary>
        /// <param name="filename">Nombre o ruta donde se guarda.</param>
        /// <param name="data">Lista a guardar.</param>
        /// <returns>True si se pudo guardar.</returns>
        public bool SaveData<T>(string filename, List<T> data);

        /// <summary>Carga los datos.</summary>
        /// <param name="filename">Nombre o ruta de donde se lee.</param>
        /// <returns>La lista cargada.</returns>
        public List<T> LoadData<T>(string filename);
    }
}
