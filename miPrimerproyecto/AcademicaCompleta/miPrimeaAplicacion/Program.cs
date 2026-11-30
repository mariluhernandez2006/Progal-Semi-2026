using System;
using System.IO;
using System.Windows.Forms;

namespace miPrimeaAplicacion
{
    internal static class Program
    {
        private static string BuscarCarpetaDatos()
        {
            // Identificar el MDF sin depender de una cantidad fija de carpetas.
            DirectoryInfo carpeta = new DirectoryInfo(
                AppDomain.CurrentDomain.BaseDirectory);
            while (carpeta != null)
            {
                string[] ubicaciones = {
                    Path.Combine(carpeta.FullName, "miPrimerproyecto", "academica"),
                    Path.Combine(carpeta.FullName, "academica"),
                    carpeta.FullName
                };

                foreach (string ubicacion in ubicaciones)
                {
                    if (File.Exists(Path.Combine(ubicacion, "db_academica.mdf")))
                        return ubicacion;
                }
                carpeta = carpeta.Parent;
            }
            return null;
        }

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string carpetaDatos = BuscarCarpetaDatos();
            if (carpetaDatos == null)
            {
                MessageBox.Show(
                    "No se encontró automáticamente db_academica.mdf. " +
                    "Selecciona el archivo de la base de datos que utilizabas " +
                    "en el proyecto Académica anterior.",
                    "Seleccionar base de datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                using (OpenFileDialog selector = new OpenFileDialog())
                {
                    selector.Title = "Selecciona db_academica.mdf";
                    selector.Filter = "Base de datos SQL Server (*.mdf)|*.mdf";
                    selector.FileName = "db_academica.mdf";
                    selector.CheckFileExists = true;

                    if (selector.ShowDialog() != DialogResult.OK)
                        return;

                    carpetaDatos = Path.GetDirectoryName(selector.FileName);
                }
            }

            AppDomain.CurrentDomain.SetData("DataDirectory", carpetaDatos);

            try
            {
                Conexion.PrepararBaseDatos();
                Application.Run(new frmPrincipal());
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo iniciar Académica. Verifica que LocalDB esté " +
                    "activo y que seleccionaste la base de datos correcta.\n\n" +
                    ex.Message,
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
