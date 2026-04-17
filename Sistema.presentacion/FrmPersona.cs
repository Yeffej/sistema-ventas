using Sistema.entidad;
using Sistema.negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Sistema.presentacion.Utilidades;

namespace Sistema.presentacion
{
    public partial class FrmPersona : Form
    {

        private TipoPersona tipoPersona;
        private int id = 0;

        public FrmPersona(TipoPersona tipo)
        {
            InitializeComponent();


            tipoPersona = tipo;
            switch (tipoPersona)
            {
                case TipoPersona.Proveedor:
                    LblTitulo.Text = "Proveedores";
                    this.Text = "Proveedores";
                    break;

                case TipoPersona.Cliente:
                    LblTitulo.Text = "Clientes";
                    this.Text = "Clientes";
                    break;

                default:
                    LblTitulo.Text = string.Empty;
                    break;
            }
        }

        #region MisFunciones
        private void Formato()
        {
            DgvListado.ColumnHeadersDefaultCellStyle.SelectionBackColor = SystemColors.Control;
            DgvListado.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DgvListado.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DgvListado.DefaultCellStyle.Padding = new Padding(0, 5, 0, 5);
            DgvListado.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            DgvListado.Columns[3].Width = 100;
            DgvListado.Columns[4].Width = 180;
            DgvListado.Columns[4].HeaderText = "Tipo Documento";
            DgvListado.Columns[5].Width = 180;
            DgvListado.Columns[5].HeaderText = "Número Documento";
            DgvListado.Columns[6].Width = 130;
            DgvListado.Columns[6].HeaderText = "Dirección";
            DgvListado.Columns[7].Width = 150;
            DgvListado.Columns[7].HeaderText = "Teléfono";
            DgvListado.Columns[8].Width = 150;
        }

        private void EstadoInicial()
        {
            this.id = 0;
            BtnEliminar.Visible = false;
            BtnActualizar.Visible = false;
            BtnInsertar.Visible = true;
            ChkSeleccionar.Checked = false;
            DgvListado.Columns[0].Visible = false;
            DgvListado.Columns[1].Visible = false;
            DgvListado.Columns[2].Visible = false;

            TxtBuscar.Clear();
            TxtNombre.Clear();
            TxtNumDocumento.Clear();
            TxtDireccion.Clear();
            TxtTelefono.Clear();
            TxtEmail.Clear();

            CboTipoDocumento.SelectedIndex = 0;
        }

        private void RefrescarApp()
        {
            this.Listar();
            this.Formato();
            this.EstadoInicial();
        }

        private void Listar()
        {
            try
            {
                switch (tipoPersona)
                {
                    case TipoPersona.Proveedor:
                        DgvListado.DataSource = NPersona.ListarProveedores();
                        break;

                    case TipoPersona.Cliente:
                        DgvListado.DataSource = NPersona.ListarClientes();
                        break;

                    default:
                        break;
                }

                LblTotal.Text = "Total Registros: " + DgvListado.Rows.Count;
            }
            catch (Exception ex)
            {
                MsgError(ex.Message);
            }
        }

        private void Buscar()
        {
            try
            {
                if (TxtBuscar.Text.Length < 1)
                {
                    this.Listar();
                    return;
                }

                switch (tipoPersona)
                {
                    case TipoPersona.Proveedor:
                        DgvListado.DataSource = NPersona.BuscarProveedores(TxtBuscar.Text.Trim());
                        break;

                    case TipoPersona.Cliente:
                        DgvListado.DataSource = NPersona.BuscarClientes(TxtBuscar.Text.Trim());
                        break;

                    default:
                        break;
                }
            }
            catch (Exception err)
            {
                MsgError(err.Message);
            }
        }

        private bool RevisarCamposObligatorios()
        {
            if (TxtNombre.Text.Length < 1)
            {
                MsgError("El campo Nombre es obligatorio y se encuentra vacío. Complete este campo para poder continuar");
                return false;
            }

            if (TxtNumDocumento.Text.Length < 1)
            {
                MsgError("El campo Número de Documento es obligatorio y se encuentra vacío. Complete este campo para poder continuar");
                return false;
            }

            return true;
        }
        #endregion

        private void FrmPersona_Load(object sender, EventArgs e)
        {
            this.RefrescarApp();
        }

        private void ChkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            BtnEliminar.Visible = ChkSeleccionar.Checked;
            DgvListado.Columns[0].Visible = ChkSeleccionar.Checked;
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
            this.Formato();
        }

        private void BtnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RevisarCamposObligatorios()) return;
                Persona persona = new Persona();
                persona.Nombre = TxtNombre.Text.Trim();
                persona.TipoPersona = tipoPersona.ToString();
                persona.TipoDocumento = Convert.ToString(CboTipoDocumento.SelectedItem);
                persona.NumDocumento = TxtNumDocumento.Text.Trim();
                persona.Direccion = TxtDireccion.Text.Trim();
                persona.Telefono = TxtTelefono.Text.Trim();
                persona.Email = TxtEmail.Text.Trim().ToLower();

                string resultado = NPersona.Insertar(persona);

                if (resultado == "OK")
                {
                    MsgOk($"El {tipoPersona} se ha insertado correctamente");
                    this.RefrescarApp();
                    TabPrincipal.SelectedIndex = 0;
                }
                else
                {
                    MsgError(resultado);
                }

            }
            catch (Exception ex)
            {
                MsgError(ex.Message);
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RevisarCamposObligatorios()) return;
                Persona persona = new Persona();
                persona.IdPersona = this.id;
                persona.Nombre = TxtNombre.Text.Trim();
                persona.TipoPersona = tipoPersona.ToString();
                persona.TipoDocumento = Convert.ToString(CboTipoDocumento.SelectedItem);
                persona.NumDocumento = TxtNumDocumento.Text.Trim();
                persona.Direccion = TxtDireccion.Text.Trim();
                persona.Telefono = TxtTelefono.Text.Trim();
                persona.Email = TxtEmail.Text.Trim().ToLower();

                string resultado = NPersona.Actualizar(persona);

                if (resultado == "OK")
                {
                    MsgOk($"El {tipoPersona} se ha actualizado correctamente");
                    this.RefrescarApp();
                    TabPrincipal.SelectedIndex = 0;
                }
                else
                {
                    MsgError(resultado);
                }

            }
            catch (Exception ex)
            {
                MsgError(ex.Message);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.EstadoInicial();
            TabPrincipal.SelectedIndex = 0;
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show($"Seguro que desea eliminar lo(s) {tipoPersona}(s)", $"Eliminar {tipoPersona}", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No) return;

                bool huboCambios = false;
                foreach (DataGridViewRow row in DgvListado.Rows)
                {
                    if (Convert.ToBoolean(row.Cells["Seleccionar"].Value))
                    {
                        int id = Convert.ToInt32(row.Cells["ID"].Value);
                        string nombre = row.Cells["Nombre"].Value.ToString();

                        string resultado = NPersona.Eliminar(id);

                        if (resultado == "OK")
                        {
                            huboCambios = true;
                            MsgOk($"El {tipoPersona} {nombre} se ha eliminado correctamente");
                        }
                        else
                        {
                            MsgError(resultado);
                        }
                    }
                }

                if (huboCambios)
                {
                    this.RefrescarApp();
                    TabPrincipal.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MsgError(ex.Message);
            }
        }

        private void DgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DgvListado.Columns["Seleccionar"].Index == e.ColumnIndex)
            {
                DataGridViewRow currentRow = DgvListado.Rows[e.RowIndex];
                currentRow.Cells["Seleccionar"].Value = !Convert.ToBoolean(currentRow.Cells["Seleccionar"].Value);
            }
        }

        private void DgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.id = Convert.ToInt32(DgvListado.CurrentRow.Cells["ID"].Value);

                TxtNombre.Text = Convert.ToString(DgvListado.CurrentRow.Cells["Nombre"].Value);
                TxtNumDocumento.Text = Convert.ToString(DgvListado.CurrentRow.Cells["Num_Documento"].Value);
                TxtDireccion.Text = Convert.ToString(DgvListado.CurrentRow.Cells["Direccion"].Value);
                TxtTelefono.Text = Convert.ToString(DgvListado.CurrentRow.Cells["Telefono"].Value);
                TxtEmail.Text = Convert.ToString(DgvListado.CurrentRow.Cells["Email"].Value);
                string tipoDocumento = Convert.ToString(DgvListado.CurrentRow.Cells["Tipo_Documento"].Value);
                CboTipoDocumento.SelectedIndex = CboTipoDocumento.FindStringExact(tipoDocumento);

                BtnActualizar.Visible = true;
                BtnInsertar.Visible = false;
                TabPrincipal.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MsgError(ex.Message);
            }
        }
    }
}
