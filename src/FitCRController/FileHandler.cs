using FitCRController.Abstractions;
using System.Reflection;

namespace FitCRController
{
    /// <summary>Implementación de IDataHandler que carga y guarda los datos en archivos csv. Usa reflexión para crear los objetos de cualquier tipo a partir de cada línea.</summary>
    public class FileHandler : IDataHandler
    {
        /// <summary>Errores encontrados en la última carga, por ejemplo líneas que no se pudieron leer.</summary>
        public List<string> Errors { get; } = new List<string>();

        /// <summary>Carga los datos de un archivo csv. Salta la primera línea (encabezado) y las líneas dañadas, anotando el error de cada una.</summary>
        /// <param name="filename">Ruta del archivo csv.</param>
        /// <returns>La lista de objetos creados, vacía si el archivo no existe.</returns>
        public List<T> LoadData<T>(string filename)
        {
            this.Errors.Clear();
            var data = new List<T>();

            if (string.IsNullOrWhiteSpace(filename) || !File.Exists(filename))
            {
                this.Errors.Add($"No se encontró el archivo '{filename}'.");
                return data;
            }

            string[] lines;
            try
            {
                lines = File.ReadAllLines(filename);
            }
            catch (IOException)
            {
                this.Errors.Add($"No se pudo abrir el archivo '{Path.GetFileName(filename)}'.");
                return data;
            }

            for (var i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                {
                    continue;
                }

                try
                {
                    var lineElements = lines[i].Split(',');
                    data.Add((T)Activator.CreateInstance(typeof(T), lineElements)!);
                }
                catch (Exception ex) when (ex is TargetInvocationException || ex is MissingMethodException)
                {
                    this.Errors.Add($"No se pudo leer la línea {i + 1} del archivo '{Path.GetFileName(filename)}'.");
                }
            }

            return data;
        }

        /// <summary>Guarda los datos en un archivo csv, conservando el encabezado que ya tenía.</summary>
        /// <param name="filename">Ruta del archivo csv.</param>
        /// <param name="data">Lista a guardar.</param>
        /// <returns>True si se pudo guardar.</returns>
        public bool SaveData<T>(string filename, List<T> data)
        {
            if (string.IsNullOrWhiteSpace(filename) || data == null)
            {
                return false;
            }

            try
            {
                var lines = new List<string>();

                if (File.Exists(filename))
                {
                    var header = File.ReadLines(filename).FirstOrDefault();
                    if (header != null)
                    {
                        lines.Add(header);
                    }
                }

                lines.AddRange(data.Select(element => element?.ToString() ?? string.Empty));
                File.WriteAllLines(filename, lines);
                return true;
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                return false;
            }
        }
    }
}
