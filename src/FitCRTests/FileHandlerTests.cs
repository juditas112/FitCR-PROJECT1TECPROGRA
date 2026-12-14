 using FitCRController;
using FitCRModels;

namespace FitCRTests
{
    /// <summary>pruebas de la lectura y escritura de archivos csv.</summary>
    public class FileHandlerTests
    {
        /// <summary>si el archivo no existe, devuelve una lista vacía y deja un error.</summary>
        [Fact]
        public void LoadData_MissingFile_ReturnsEmptyAndError()
        {
            var handler = new FileHandler();

            var data = handler.LoadData<Visit>(Path.Combine(Path.GetTempPath(), "no-existe-" + Guid.NewGuid() + ".csv"));

            Assert.Empty(data);
            Assert.Single(handler.Errors);
        }

        /// <summary>un archivo ya guardado se puede volver a leer.</summary>
        [Fact]
        public void SaveData_ThenLoadData_KeepsRowsAndHeader()
        {
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".csv");
            try
            {
                File.WriteAllLines(path, new[] { "id,userId,date" });
                var handler = new FileHandler();
                var visits = new List<Visit>
                {
                    new Visit("V0001", "U001", "2026-11-03 10:00"),
                    new Visit("V0002", "U002", "2026-11-04 11:30"),
                };

                var saved = handler.SaveData(path, visits);
                var loaded = handler.LoadData<Visit>(path);

                Assert.True(saved);
                Assert.Equal(2, loaded.Count);
                Assert.Equal("V0002", loaded[1].Id);
                Assert.Equal("id,userId,date", File.ReadAllLines(path)[0]);
            }
            finally
            {
                File.Delete(path);
            }
        }

        /// <summary>una línea dañada se omite, anota el error y las demás líneas sí se cargan.</summary>
        [Fact]
        public void LoadData_BadLine_SkipsItAndReportsError()
        {
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".csv");
            try
            {
                File.WriteAllLines(path, new[] { "id,userId,date", "V0001,U001,2026-11-03 10:00", "V0002,U001,esto-no-es-fecha" });
                var handler = new FileHandler();

                var loaded = handler.LoadData<Visit>(path);

                Assert.Single(loaded);
                Assert.Single(handler.Errors);
            }
            finally
            {
                File.Delete(path);
            }
        }

        /// <summary>las líneas en blanco se ignoran sin dar error.</summary>
        [Fact]
        public void LoadData_BlankLine_IsIgnored()
        {
            var path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".csv");
            try
            {
                File.WriteAllLines(path, new[] { "id,userId,date", string.Empty, "V0001,U001,2026-11-03 10:00" });
                var handler = new FileHandler();

                var loaded = handler.LoadData<Visit>(path);

                Assert.Single(loaded);
                Assert.Empty(handler.Errors);
            }
            finally
            {
                File.Delete(path);
            }
        }
    }
}