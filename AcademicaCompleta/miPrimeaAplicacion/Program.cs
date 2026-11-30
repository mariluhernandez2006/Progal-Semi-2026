using System;
using System.IO;
using System.Windows.Forms;

namespace miPrimeaAplicacion
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Se reutiliza la base de datos del proyecto que ya funciona en main.
            string carpetaDatos = Path.GetFullPath(Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                @"..\..\..\..\miPrimerproyecto\academica"));
            string archivo = Path.Combine(carpetaDatos, "db_academica.mdf");
            if (!File.Exists(archivo))
            {
                MessageBox.Show("No se encontró la base de datos en:\n" + archivo +
                    "\nClona el repositorio completo, conservando la carpeta miPrimerproyecto.",
                    "Falta la base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AppDomain.CurrentDomain.SetData("DataDirectory", carpetaDatos);
            try
            {
                Conexion.PrepararBaseDatos();
                Application.Run(new frmPrincipal());
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo iniciar Académica:\n" + ex.Message,
                    "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
