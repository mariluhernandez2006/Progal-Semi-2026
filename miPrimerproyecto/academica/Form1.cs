using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace academica
{
    public partial class Form1 : Form
    {
        private readonly BindingSource bsAlumnos = new BindingSource();

        public Form1()
        {
            InitializeComponent();

            // Conecta los eventos una sola vez.
            Load -= Form1_Load;
            Load += Form1_Load;

            btnagregar.Click -= btnagregar_Click;
            btnagregar.Click += btnagregar_Click;

            btnmodificar.Click -= btnmodificar_Click;
            btnmodificar.Click += btnmodificar_Click;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CargarAlumnos();

            bindingNavigator1.BindingSource = bsAlumnos;
            bindingNavigator1.AddNewItem = null;
            bindingNavigator1.DeleteItem = null;
            bindingNavigatorAddNewItem.Enabled = false;
            bindingNavigatorDeleteItem.Enabled = false;

            txtcodigo.DataBindings.Clear();
            txtnombre.DataBindings.Clear();
            txtdireccion.DataBindings.Clear();
            txttelefono.DataBindings.Clear();
            txtemail.DataBindings.Clear();

            txtcodigo.DataBindings.Add(
                "Text", bsAlumnos, "codigo", true,
                DataSourceUpdateMode.OnPropertyChanged);

            txtnombre.DataBindings.Add(
                "Text", bsAlumnos, "nombre", true,
                DataSourceUpdateMode.OnPropertyChanged);

            txtdireccion.DataBindings.Add(
                "Text", bsAlumnos, "direccion", true,
                DataSourceUpdateMode.OnPropertyChanged);

            txttelefono.DataBindings.Add(
                "Text", bsAlumnos, "telefono", true,
                DataSourceUpdateMode.OnPropertyChanged);

            txtemail.DataBindings.Add(
                "Text", bsAlumnos, "email", true,
                DataSourceUpdateMode.OnPropertyChanged);
        }

        private void AsegurarTablaAlumnos(SqlConnection conexionSql)
        {
            const string crearTabla = @"
IF OBJECT_ID(N'dbo.alumnos', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.alumnos
    (
        idAlumno INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
        codigo NVARCHAR(25) NOT NULL,
        nombre NVARCHAR(100) NOT NULL,
        direccion NVARCHAR(120) NULL,
        telefono NVARCHAR(20) NULL,
        email NVARCHAR(120) NULL
    );
END";

            using (SqlCommand comando = new SqlCommand(crearTabla, conexionSql))
            {
                comando.ExecuteNonQuery();
            }
        }

        private void CargarAlumnos()
        {
            DataTable tabla = new DataTable();

            try
            {
                using (SqlConnection conexionSql = conexion.ObtenerConexion())
                {
                    conexionSql.Open();
                    AsegurarTablaAlumnos(conexionSql);

                    using (SqlDataAdapter adaptador = new SqlDataAdapter(
                        "SELECT idAlumno, codigo, nombre, direccion, telefono, email " +
                        "FROM dbo.alumnos ORDER BY idAlumno",
                        conexionSql))
                    {
                        adaptador.Fill(tabla);
                    }
                }

                bsAlumnos.DataSource = tabla;
            }
            catch (SqlException ex)
            {
                MessageBox.Show(
                    "No se pudo acceder a la tabla alumnos de la base de datos. " +
                    "Comprueba que el MDF correcto esté conectado y que tengas permisos.\n\n" +
                    ex.Message,
                    "Error de base de datos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                bsAlumnos.DataSource = tabla;
            }
        }

        private bool ValidarAlumno()
        {
            if (string.IsNullOrWhiteSpace(txtcodigo.Text) ||
                string.IsNullOrWhiteSpace(txtnombre.Text))
            {
                MessageBox.Show("Escribe el código y el nombre.");
                return false;
            }

            if (txtcodigo.Text.Trim().Length > 25 ||
                txtnombre.Text.Trim().Length > 100 ||
                txtdireccion.Text.Trim().Length > 120 ||
                txttelefono.Text.Trim().Length > 20 ||
                txtemail.Text.Trim().Length > 120)
            {
                MessageBox.Show("Revisa el tamaño de los datos: código máximo 25, " +
                    "nombre 100, dirección 120, teléfono 20 y correo 120 caracteres.");
                return false;
            }

            return true;
        }

        private void btnagregar_Click(object sender, EventArgs e)
        {
            if (!ValidarAlumno()) return;

            try
            {
                using (SqlConnection conexionSql = conexion.ObtenerConexion())
                using (SqlCommand comando = new SqlCommand(
                    "INSERT INTO dbo.alumnos " +
                    "(codigo, nombre, direccion, telefono, email) " +
                    "VALUES (@codigo, @nombre, @direccion, @telefono, @email)",
                    conexionSql))
                {
                    comando.Parameters.AddWithValue("@codigo", txtcodigo.Text.Trim());
                    comando.Parameters.AddWithValue("@nombre", txtnombre.Text.Trim());
                    comando.Parameters.AddWithValue("@direccion", ValorONull(txtdireccion.Text));
                    comando.Parameters.AddWithValue("@telefono", ValorONull(txttelefono.Text));
                    comando.Parameters.AddWithValue("@email", ValorONull(txtemail.Text));

                    conexionSql.Open();
                    comando.ExecuteNonQuery();
                }

                CargarAlumnos();
                bsAlumnos.MoveLast();
                MessageBox.Show("Registro agregado.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo agregar el alumno.\n\n" + ex.Message,
                    "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnmodificar_Click(object sender, EventArgs e)
        {
            DataRowView registro = bsAlumnos.Current as DataRowView;
            if (registro == null)
            {
                MessageBox.Show("No hay un registro seleccionado. Usa la barra de navegación.");
                return;
            }

            if (!ValidarAlumno()) return;

            int idAlumno = Convert.ToInt32(registro["idAlumno"]);

            try
            {
                int filas;
                using (SqlConnection conexionSql = conexion.ObtenerConexion())
                using (SqlCommand comando = new SqlCommand(
                    "UPDATE dbo.alumnos SET codigo = @codigo, nombre = @nombre, " +
                    "direccion = @direccion, telefono = @telefono, email = @email " +
                    "WHERE idAlumno = @idAlumno",
                    conexionSql))
                {
                    comando.Parameters.AddWithValue("@codigo", txtcodigo.Text.Trim());
                    comando.Parameters.AddWithValue("@nombre", txtnombre.Text.Trim());
                    comando.Parameters.AddWithValue("@direccion", ValorONull(txtdireccion.Text));
                    comando.Parameters.AddWithValue("@telefono", ValorONull(txttelefono.Text));
                    comando.Parameters.AddWithValue("@email", ValorONull(txtemail.Text));
                    comando.Parameters.AddWithValue("@idAlumno", idAlumno);

                    conexionSql.Open();
                    filas = comando.ExecuteNonQuery();
                }

                CargarAlumnos();
                MessageBox.Show(filas > 0 ? "Registro modificado." :
                    "El registro seleccionado ya no existe en la base de datos.");
            }
            catch (SqlException ex)
            {
                MessageBox.Show("No se pudo modificar el alumno.\n\n" + ex.Message,
                    "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private object ValorONull(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
                return DBNull.Value;

            return texto.Trim();
        }
    }
}