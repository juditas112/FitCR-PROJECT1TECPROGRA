using FitCRModels;

namespace FitCRController
{
    /// <summary>Clase estática con la configuración de la aplicación, por ejemplo dónde están los archivos.</summary>
    public static class Configuration
    {
        private const string FilesFolderName = "Files";

        private static readonly string FilesFolderPath = FindFilesFolder();

        private static readonly Dictionary<Type, string> FileNames = new Dictionary<Type, string>
        {
            { typeof(BasicUser), "users.csv" },
            { typeof(Trainer), "trainers.csv" },
            { typeof(Administrator), "administrators.csv" },
            { typeof(Payment), "payments.csv" },
            { typeof(GymClass), "gymclasses.csv" },
            { typeof(Routine), "routines.csv" },
            { typeof(Exercise), "exercises.csv" },
            { typeof(RoutineIncrease), "routineincreases.csv" },
            { typeof(Visit), "visits.csv" },
            { typeof(Measurement), "measurements.csv" },
            { typeof(Goal), "goals.csv" },
            { typeof(Badge), "badges.csv" },
            { typeof(Notification), "notifications.csv" },
        };

        /// <summary>Ruta de la carpeta donde están los archivos csv.</summary>
        public static string FilesFolder => FilesFolderPath;

        /// <summary>Obtiene la ruta del archivo donde se guarda un tipo de dato.</summary>
        /// <returns>La ruta completa del archivo.</returns>
        public static string GetFilePath<T>()
        {
            return Path.Combine(FilesFolderPath, FileNames[typeof(T)]);
        }

        private static string FindFilesFolder()
        {
            var directory = new DirectoryInfo(AppContext.BaseDirectory);
            while (directory != null)
            {
                var candidate = Path.Combine(directory.FullName, FilesFolderName);
                if (Directory.Exists(candidate))
                {
                    return candidate;
                }

                directory = directory.Parent;
            }

            return Path.Combine(AppContext.BaseDirectory, FilesFolderName);
        }
    }
}
