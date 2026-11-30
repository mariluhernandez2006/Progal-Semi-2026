using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace miPrimeaAplicacion {
    public partial class Form1 : Form {
        public Form1() {
            InitializeComponent();
        }
        Conexion objConexion = new Conexion();
        DataSet ds = new DataSet();
        DataTable dt = new DataTable();
        String accion = "nuevo";
        int posicion = 0;
        private void Form1_Load(object sender, EventArgs e)
        {
            obtenerDatos();
        }
        private void obtenerDatos()
        {
            ds.Clear();
            ds = objConexion.obtenerDatos();
            dt = ds.Tables["alumnos"];
            dt.PrimaryKey = new DataColumn[] { dt.Columns["idAlumno"] };
            posicion = dt.Rows.Count == 0 ? 0 : Math.Min(posicion, dt.Rows.Count - 1);

            grdDatosAlumnos.DataSource = dt.DefaultView;
            mostrarDatos();
        }
        private void mostrarDatos()
        {
            if (dt.Rows.Count > 0){
                if (posicion < 0 || posicion >= dt.Rows.Count) posicion = 0;
                idAlumno.Text = dt.Rows[posicion]["idAlumno"].ToString();
                txtCodigoAlumno.Text = dt.Rows[posicion]["codigo"].ToString();
                txtNombreAlumno.Text = dt.Rows[posicion]["nombre"].ToString();
                txtDireccionAlumno.Text = dt.Rows[posicion]["direccion"].ToString();
                txtTelefonoAlumno.Text = dt.Rows[posicion]["telefono"].ToString();
                txtEmailAlumno.Text = dt.Rows[posicion]["email"].ToString();

                lblRegistrosAlumnos.Text = (posicion + 1) + " de " + dt.Rows.Count;
            }
            else
            {
                limpiarControles();
                lblRegistrosAlumnos.Text = "0 de 0";
            }
        }
        private void limpiarControles()
        {
            idAlumno.Text = "";
            txtCodigoAlumno.Text = "";
            txtNombreAlumno.Text = "";
            txtDireccionAlumno.Text = "";
            txtTelefonoAlumno.Text = "";
            txtEmailAlumno.Text = "";
        }

        private void activarDesactivarCtrls(Boolean estado)
        {
            grbDatos.Enabled = estado;
            grbNavegacion.Enabled = !estado;
            btnEliminarAlumno.Enabled = !estado;
            txtBuscarAlumnos.Enabled = !estado;
        }
        private bool ValidarDatos()
        {
            if (string.IsNullOrWhiteSpace(txtCodigoAlumno.Text) || string.IsNullOrWhiteSpace(txtNombreAlumno.Text))
            {
                MessageBox.Show("Ingresa código y nombre."); return false;
            }
            if (txtCodigoAlumno.Text.Trim().Length > 25 ||
                txtNombreAlumno.Text.Trim().Length > 100 ||
                txtDireccionAlumno.Text.Trim().Length > 120 ||
                txtTelefonoAlumno.Text.Trim().Length > 20 ||
                txtEmailAlumno.Text.Trim().Length > 120)
            {
                MessageBox.Show("Hay datos más largos que el tamaño permitido."); return false;
            }
            return true;
        }

        private void btnAgregarAlumno_Click(object sender, EventArgs e)
        {
            if (btnAgregarAlumno.Text == "Agregar" || btnAgregarAlumno.Text == "Nuevo"){
                btnAgregarAlumno.Text = "Guardar";
                btnModificarALumno.Text = "Cancelar";

                accion = "nuevo";
                limpiarControles();

                activarDesactivarCtrls(true);
            }else{//Guardar
                if (!ValidarDatos()) return;
                String[] alumnos = {
                    idAlumno.Text, txtCodigoAlumno.Text, txtNombreAlumno.Text, txtDireccionAlumno.Text,
                    txtTelefonoAlumno.Text, txtEmailAlumno.Text
                };
                String respuesta = objConexion.administrarDatosAlumnos(alumnos, accion);
                if (respuesta != "1"){
                    MessageBox.Show(respuesta, "Error al guardar alumnos.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                } else{
                    activarDesactivarCtrls(false);
                    btnAgregarAlumno.Text = "Nuevo";
                    btnModificarALumno.Text = "Modificar";
                    obtenerDatos();
                }
            }
        }
        private void btnModificarALumno_Click(object sender, EventArgs e)
        {
            if (btnModificarALumno.Text == "Modificar"){
                if (dt.Rows.Count == 0) { MessageBox.Show("No hay registros para modificar."); return; }
                btnAgregarAlumno.Text = "Guardar";
                btnModificarALumno.Text = "Cancelar";
                activarDesactivarCtrls(true);
                accion = "modificar";
            }else{//Guardar
                mostrarDatos();
                activarDesactivarCtrls(false);
                btnAgregarAlumno.Text = "Agregar";
                btnModificarALumno.Text = "Modificar";
            }
        }

        private void btnSiguienteAlumno_Click(object sender, EventArgs e)
        {
            if (posicion < dt.Rows.Count - 1) {
                posicion++;// posicion=posicion+1
                mostrarDatos();
            }else{
                MessageBox.Show("Estas en el ultimo registro.", "Navegacion de Alumnos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void btnAnteriorAlumno_Click(object sender, EventArgs e)
        {
            if (posicion > 0){
                posicion--;// posicion=posicion-1
                mostrarDatos();
            }else{
                MessageBox.Show("Estas en el primer registro.", "Navegacion de Alumnos", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

        }

        private void btnUltimoAlumno_Click(object sender, EventArgs e)
        {
            if (dt.Rows.Count == 0) return;
            posicion = dt.Rows.Count - 1;
            mostrarDatos();
        }

        private void btnPrimeroAlumno_Click(object sender, EventArgs e)
        {
            posicion = 0;
            mostrarDatos();
        }

        private void btnEliminarAlumno_Click(object sender, EventArgs e)
        {
            if (dt.Rows.Count == 0) return;
            if (MessageBox.Show("Esta seguro de eliminar a " + txtNombreAlumno.Text,
                "Eliminando alumnos", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                String respuesta = objConexion.administrarDatosAlumnos(
                    new String[] { idAlumno.Text, "", "", "", "" }, "eliminar"
                );
                if (respuesta != "1"){
                    MessageBox.Show(respuesta, "Error al eliminar alumnos.", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }else{
                    posicion = 0;
                    obtenerDatos();
                }
            }

        }
        private void txtBuscarAlumnos_KeyUp(object sender, KeyEventArgs e)
        {
            try
            {
                filtrarDatos(txtBuscarAlumnos.Text);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private static string EscaparFiltro(string texto)
        {
            return (texto ?? "").Replace("'", "''").Replace("[", "[[]")
                .Replace("%", "[%]").Replace("*", "[*]");
        }

        private void filtrarDatos(String valor)
        {
            try
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = "Convert(codigo, 'System.String') LIKE '%" + EscaparFiltro(valor) + "%' OR nombre LIKE '%" + EscaparFiltro(valor) + "%'";
                grdDatosAlumnos.DataSource = dv;
                if (dv.Count > 0) seleccionarAlumno();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void seleccionarAlumno()
        {
            try
            {
                if (grdDatosAlumnos.CurrentRow == null){
                    MessageBox.Show("No hay filas que mostrar");
                    return;
                }
                String id = grdDatosAlumnos.CurrentRow.Cells["id"].Value.ToString();
                DataRow fila = dt.Rows.Find(id);
                if (fila != null)
                {
                    posicion = dt.Rows.IndexOf(fila);
                    mostrarDatos();
                }
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
