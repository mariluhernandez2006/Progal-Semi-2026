using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace miPrimeaAplicacion
{
    public partial class frmPeriodos : Form
    {
        public frmPeriodos()
        {
            InitializeComponent();
        }

        private void periodosBindingNavigatorSaveItem_Click(object sender, EventArgs e)
        {
            try
            {
                this.Validate();
                this.periodosBindingSource.EndEdit();

                // Validar las filas antes de enviar los cambios a SQL Server.
                foreach (DataRow fila in this.db_academicaDataSet.periodos.Rows)
                {
                    if (fila.RowState == DataRowState.Deleted) continue;
                    if (fila.IsNull("fecha"))
                    {
                        MessageBox.Show("Debes indicar una fecha para cada período.");
                        return;
                    }
                    if (!fila.IsNull("periodo") &&
                        fila["periodo"].ToString().Trim().Length > 10)
                    {
                        MessageBox.Show("El período no puede superar 10 caracteres.");
                        return;
                    }
                }

                this.tableAdapterManager.UpdateAll(this.db_academicaDataSet);
                this.periodosTableAdapter.Fill(this.db_academicaDataSet.periodos);
                MessageBox.Show("Períodos guardados correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron guardar los períodos.\n\n" + ex.Message,
                    "Error al guardar", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmPeriodos_Load(object sender, EventArgs e)
        {
            try
            {
                this.periodosTableAdapter.Fill(this.db_academicaDataSet.periodos);
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudieron cargar los períodos.\n\n" + ex.Message,
                    "Error de base de datos", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
