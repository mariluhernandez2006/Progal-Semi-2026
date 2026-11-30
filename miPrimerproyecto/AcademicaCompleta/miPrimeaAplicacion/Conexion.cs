using System;
using System.Data;
using System.Data.SqlClient;

namespace miPrimeaAplicacion
{
    internal class Conexion
    {
        public SqlConnection objConexion = new SqlConnection();
        public SqlCommand objComando = new SqlCommand();
        public SqlDataAdapter objDataAdapter = new SqlDataAdapter();
        private DataSet objDs = new DataSet();

        private static string Cadena
        {
            get
            {
                return @"Data Source=(LocalDB)\MSSQLLocalDB;" +
                    @"AttachDbFilename=|DataDirectory|\db_academica.mdf;" +
                    "Integrated Security=True;Connect Timeout=30";
            }
        }

        public Conexion()
        {
            objConexion.ConnectionString = Cadena;
            objConexion.Open();
        }

        // Crea solo las tablas que falten; nunca borra información existente.
        public static void PrepararBaseDatos()
        {
            using (var cn = new SqlConnection(Cadena))
            {
                cn.Open();
                const string sql = @"
IF OBJECT_ID(N'dbo.alumnos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.alumnos (
        idAlumno INT IDENTITY(1,1) PRIMARY KEY,
        codigo NVARCHAR(25) NOT NULL,
        nombre NVARCHAR(100) NOT NULL,
        direccion NVARCHAR(120) NULL,
        telefono NVARCHAR(20) NULL,
        email NVARCHAR(120) NULL
    );
END;
IF OBJECT_ID(N'dbo.materias', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.materias (
        idMateria INT IDENTITY(1,1) PRIMARY KEY,
        codigo NVARCHAR(25) NOT NULL,
        nombre NVARCHAR(100) NOT NULL,
        uv INT NOT NULL DEFAULT(0)
    );
END;
IF OBJECT_ID(N'dbo.periodos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.periodos (
        idPeriodo INT IDENTITY(1,1) PRIMARY KEY,
        fecha DATETIME NOT NULL,
        periodo NVARCHAR(10) NULL
    );
END;";
                using (var cmd = new SqlCommand(sql, cn))
                    cmd.ExecuteNonQuery();
            }
        }

        public DataSet obtenerDatos()
        {
            objDs.Clear();
            using (var alumnos = new SqlDataAdapter(
                "SELECT idAlumno, codigo, nombre, direccion, telefono, email FROM dbo.alumnos",
                objConexion))
            {
                alumnos.Fill(objDs, "alumnos");
            }
            using (var materias = new SqlDataAdapter(
                "SELECT idMateria, codigo, nombre, uv FROM dbo.materias",
                objConexion))
            {
                materias.Fill(objDs, "materias");
            }
            return objDs;
        }

        public string administrarDatosAlumnos(string[] datos, string accion)
        {
            try
            {
                string sql;
                switch (accion)
                {
                    case "nuevo":
                        sql = "INSERT INTO dbo.alumnos (codigo, nombre, direccion, telefono, email) VALUES (@codigo, @nombre, @direccion, @telefono, @email)";
                        break;
                    case "modificar":
                        sql = "UPDATE dbo.alumnos SET codigo=@codigo, nombre=@nombre, direccion=@direccion, telefono=@telefono, email=@email WHERE idAlumno=@id";
                        break;
                    case "eliminar":
                        sql = "DELETE FROM dbo.alumnos WHERE idAlumno=@id";
                        break;
                    default: return "Acción no reconocida";
                }
                using (var cmd = new SqlCommand(sql, objConexion))
                {
                    if (accion != "nuevo")
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = int.Parse(datos[0]);
                    if (accion != "eliminar")
                    {
                        cmd.Parameters.Add("@codigo", SqlDbType.NVarChar, 25).Value = datos[1].Trim();
                        cmd.Parameters.Add("@nombre", SqlDbType.NVarChar, 100).Value = datos[2].Trim();
                        cmd.Parameters.Add("@direccion", SqlDbType.NVarChar, 120).Value = Nulo(datos[3]);
                        cmd.Parameters.Add("@telefono", SqlDbType.NVarChar, 20).Value = Nulo(datos[4]);
                        cmd.Parameters.Add("@email", SqlDbType.NVarChar, 120).Value = Nulo(datos[5]);
                    }
                    return cmd.ExecuteNonQuery().ToString();
                }
            }
            catch (Exception ex) { return ex.Message; }
        }

        public string administrarDatosMaterias(string[] datos, string accion)
        {
            try
            {
                string sql;
                switch (accion)
                {
                    case "nuevo":
                        sql = "INSERT INTO dbo.materias (codigo, nombre, uv) VALUES (@codigo, @nombre, @uv)";
                        break;
                    case "modificar":
                        sql = "UPDATE dbo.materias SET codigo=@codigo, nombre=@nombre, uv=@uv WHERE idMateria=@id";
                        break;
                    case "eliminar":
                        sql = "DELETE FROM dbo.materias WHERE idMateria=@id";
                        break;
                    default: return "Acción no reconocida";
                }
                using (var cmd = new SqlCommand(sql, objConexion))
                {
                    if (accion != "nuevo")
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = int.Parse(datos[0]);
                    if (accion != "eliminar")
                    {
                        cmd.Parameters.Add("@codigo", SqlDbType.NVarChar, 25).Value = datos[1].Trim();
                        cmd.Parameters.Add("@nombre", SqlDbType.NVarChar, 100).Value = datos[2].Trim();
                        cmd.Parameters.Add("@uv", SqlDbType.Int).Value = int.Parse(datos[3]);
                    }
                    return cmd.ExecuteNonQuery().ToString();
                }
            }
            catch (Exception ex) { return ex.Message; }
        }

        private static object Nulo(string valor)
        {
            return string.IsNullOrWhiteSpace(valor) ? (object)DBNull.Value : valor.Trim();
        }
    }
}
