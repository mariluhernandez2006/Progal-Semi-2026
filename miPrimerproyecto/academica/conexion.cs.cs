using System;
using System.Data.SqlClient;
using System.IO;

namespace academica
{
    class conexion
    {
        public static SqlConnection ObtenerConexion()
        {
            // Usa el archivo MDF del proyecto, sin depender de que la base
            // haya sido registrada con el nombre "db_academica".
            string carpetaProyecto = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\.."));
            string rutaBase = Path.Combine(carpetaProyecto, "db_academica.mdf");

            if (!File.Exists(rutaBase))
            {
                throw new FileNotFoundException(
                    "No se encontró db_academica.mdf. Comprueba que el archivo " +
                    "esté en la misma carpeta del archivo academica.csproj.",
                    rutaBase);
            }

            SqlConnectionStringBuilder cadena = new SqlConnectionStringBuilder();
            cadena.DataSource = @"(LocalDB)\MSSQLLocalDB";
            cadena.AttachDBFilename = rutaBase;
            cadena.IntegratedSecurity = true;
            cadena.ConnectTimeout = 30;

            return new SqlConnection(cadena.ConnectionString);
        }
    }
}
