using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;

namespace academica
{
    class conexion
    {
        public static SqlConnection ObtenerConexion()
        {
            var servidor = @"(LocalDB)\MSSQLLocalDB";
            var rutaProyecto = Path.GetFullPath(
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\.."));
            var archivo = Path.Combine(rutaProyecto, "db_academica.mdf");

            if (!File.Exists(archivo))
                throw new FileNotFoundException(
                    "No se encontró db_academica.mdf en la carpeta del proyecto.", archivo);

            var cadenaMaster = new SqlConnectionStringBuilder
            {
                DataSource = servidor,
                InitialCatalog = "master",
                IntegratedSecurity = true,
                ConnectTimeout = 30
            };

            // Una base de datos MDF puede estar registrada con su ruta como nombre.
            // Recuperamos su nombre real en SQL Server en lugar de suponer db_academica.
            string nombreBase = null;
            using (var cn = new SqlConnection(cadenaMaster.ConnectionString))
            using (var cmd = new SqlCommand(
                @"SELECT TOP (1) d.name
                  FROM sys.databases AS d
                  JOIN sys.master_files AS f ON d.database_id = f.database_id
                  WHERE f.type = 0 AND f.physical_name = @archivo", cn))
            {
                cmd.Parameters.Add("@archivo", SqlDbType.NVarChar, 4000).Value = archivo;
                cn.Open();
                nombreBase = cmd.ExecuteScalar() as string;
            }

            var cadena = new SqlConnectionStringBuilder
            {
                DataSource = servidor,
                IntegratedSecurity = true,
                ConnectTimeout = 30
            };

            if (!string.IsNullOrEmpty(nombreBase))
            {
                cadena.InitialCatalog = nombreBase;
            }
            else
            {
                // Si aún no está adjunta, utilizar el MDF original del proyecto.
                cadena.AttachDBFilename = archivo;
                cadena.InitialCatalog = "academica_proyecto";
            }

            return new SqlConnection(cadena.ConnectionString);
        }
    }
}
