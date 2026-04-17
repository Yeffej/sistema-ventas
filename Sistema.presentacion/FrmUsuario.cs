using Sistema.entidad;
using Sistema.negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.presentacion
{
    public partial class FrmUsuario : Form
    {
        private int id = 0;

        public FrmUsuario()
        {
            InitializeComponent();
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
            DgvListado.Columns[4].Width = 120;
            DgvListado.Columns[5].Width = 180;
            DgvListado.Columns[5].HeaderText = "Tipo Documento";
            DgvListado.Columns[6].Width = 180;
            DgvListado.Columns[6].HeaderText = "Número Documento";
            DgvListado.Columns[7].Width = 130;
            DgvListado.Columns[7].HeaderText = "Dirección";
            DgvListado.Columns[8].Width = 100;
            DgvListado.Columns[8].HeaderText = "Teléfono";
            DgvListado.Columns[9].Width = 100;
            DgvListado.Columns[10].Width = 100;
        }

        private void EstadoInicial()
        {
            this.id = 0;
            BtnActivar.Visible = false;
            BtnDesactivar.Visible = false;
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
            TxtClave.Clear();


            CboTipoDocumento.SelectedIndex = 0;
            try
            {
                CboRoles.SelectedIndex = 0;
            }
            catch (Exception)
            {
                Utilidades.MsgAdvertencia("No se encuntró ningún rol en la base de datos");
            }
        }

        private void RefrescarApp()
        {
            this.Listar();
            this.ListarRoles();
            this.Formato();
            this.EstadoInicial();
        }

        private void Listar()
        {
            try
            {
                DgvListado.DataSource = NUsuario.Listar();
                LblTotal.Text = "Total Registros: " + DgvListado.Rows.Count;
            }
            catch (Exception ex)
            {
                Utilidades.MsgError(ex.Message);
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

                DataTable data = NUsuario.Buscar(TxtBuscar.Text.Trim());
                DgvListado.DataSource = data;
            }
            catch (Exception err)
            {
                Utilidades.MsgError(err.Message);
            }
        }

        private void ListarRoles()
        {
            try
            {
                CboRoles.DataSource = NRol.Listar();
                CboRoles.DisplayMember = "nombre";
                CboRoles.ValueMember = "idrol";
            }
            catch (Exception ex)
            {
                Utilidades.MsgError(ex.Message);
            }
        }

        private bool RevisarCamposObligatorios(bool actualizar = false)
        {
            if (TxtNombre.Text.Length < 1)
            {
                Utilidades.MsgError("El campo Nombre es obligatorio y se encuentra vacío. Complete este campo para poder continuar");
                return false;
            }

            if (CboRoles.SelectedValue == null)
            {
                Utilidades.MsgError("El campo Rol es obligatorio y se encuentra vacío. Complete este campo para poder continuar");
                return false;
            }

            if (TxtClave.Text.Length < 1)
            {
                Utilidades.MsgError("El campo Email es obligatorio y se encuentra vacío. Complete este campo para poder continuar");
                return false;
            }

            if (TxtClave.Text.Length < 1 && !actualizar)
            {
                Utilidades.MsgError("El campo Clave es obligatorio y se encuentra vacío. Complete este campo para poder continuar");
                return false;
            }

            return true;
        }

        #endregion

        private void FrmUsuario_Load(object sender, EventArgs e)
        {
            this.Listar();
            this.ListarRoles();
            this.Formato();
            this.EstadoInicial();
        }

        private void ChkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            BtnActivar.Visible = ChkSeleccionar.Checked;
            BtnDesactivar.Visible = ChkSeleccionar.Checked;
            BtnEliminar.Visible = ChkSeleccionar.Checked;
            DgvListado.Columns[0].Visible = ChkSeleccionar.Checked;
        }

        private void BtnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RevisarCamposObligatorios()) return;
                Usuario usuario = new Usuario();
                usuario.IdRol = Convert.ToInt32(CboRoles.SelectedValue);
                usuario.Nombre = TxtNombre.Text.Trim();
                usuario.TipoDocumento = Convert.ToString(CboTipoDocumento.SelectedItem);
                usuario.NumDocumento = TxtNumDocumento.Text.Trim();
                usuario.Direccion = TxtDireccion.Text.Trim();
                usuario.Telefono = TxtTelefono.Text.Trim();
                usuario.Email = TxtEmail.Text.Trim().ToLower();
                usuario.Clave = TxtClave.Text.Trim();

                string resultado = NUsuario.Insertar(usuario);

                if (resultado == "OK")
                {
                    Utilidades.MsgOk("El usuario se ha insertado correctamente");
                    this.RefrescarApp();
                    TabPrincipal.SelectedIndex = 0;
                }
                else
                {
                    Utilidades.MsgError(resultado);
                }

            }
            catch (Exception ex)
            {
                Utilidades.MsgError(ex.Message);
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RevisarCamposObligatorios(true)) return;
                Usuario usuario = new Usuario();
                usuario.IdUsuario = this.id;
                usuario.IdRol = Convert.ToInt32(CboRoles.SelectedValue);
                usuario.Nombre = TxtNombre.Text.Trim();
                usuario.TipoDocumento = Convert.ToString(CboTipoDocumento.SelectedItem);
                usuario.NumDocumento = TxtNumDocumento.Text.Trim();
                usuario.Direccion = TxtDireccion.Text.Trim();
                usuario.Telefono = TxtTelefono.Text.Trim();
                usuario.Email = TxtEmail.Text.Trim().ToLower();
                usuario.Clave = TxtClave.Text.Trim();

                string resultado = NUsuario.Actualizar(usuario);

                if (resultado == "OK")
                {
                    Utilidades.MsgOk("El usuario se ha actualizado correctamente");
                    this.RefrescarApp();
                    TabPrincipal.SelectedIndex = 0;
                }
                else
                {
                    Utilidades.MsgError(resultado);
                }

            }
            catch (Exception ex)
            {
                Utilidades.MsgError(ex.Message);
            }
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.EstadoInicial();
            TabPrincipal.SelectedIndex = 0;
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
                string rol = Convert.ToString(DgvListado.CurrentRow.Cells["Rol"].Value);
                CboRoles.SelectedIndex = CboRoles.FindStringExact(rol);
                string tipoDocumento = Convert.ToString(DgvListado.CurrentRow.Cells["Tipo_Documento"].Value);
                CboTipoDocumento.SelectedIndex = CboTipoDocumento.FindStringExact(tipoDocumento);

                BtnActualizar.Visible = true;
                BtnInsertar.Visible = false;
                TabPrincipal.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                Utilidades.MsgError(ex.Message);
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

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
            this.Formato();
        }

        private void BtnActivar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Seguro que desea activar lo(s) usuario(s)", "Activar Usuario", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No) return;

                bool huboCambios = false;
                foreach (DataGridViewRow row in DgvListado.Rows)
                {
                    if (Convert.ToBoolean(row.Cells["Seleccionar"].Value))
                    {
                        int id = Convert.ToInt32(row.Cells["ID"].Value);
                        string nombre = row.Cells["Nombre"].Value.ToString();

                        string resultado = NUsuario.Activar(id);

                        if (resultado == "OK")
                        {
                            huboCambios = true;
                            Utilidades.MsgOk($"El usuario {nombre} se ha activado correctamente");
                        }
                        else
                        {
                            Utilidades.MsgError(resultado);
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
                Utilidades.MsgError(ex.Message);
            }
        }

        private void BtnDesactivar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Seguro que desea desactivar lo(s) usuario(s)", "Desactivar Usuario", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No) return;

                bool huboCambios = false;
                foreach (DataGridViewRow row in DgvListado.Rows)
                {
                    if (Convert.ToBoolean(row.Cells["Seleccionar"].Value))
                    {
                        int id = Convert.ToInt32(row.Cells["ID"].Value);
                        string nombre = row.Cells["Nombre"].Value.ToString();

                        string resultado = NUsuario.Desactivar(id);

                        if (resultado == "OK")
                        {
                            huboCambios = true;
                            Utilidades.MsgOk($"El usuario {nombre} se ha desactivado correctamente");
                        }
                        else
                        {
                            Utilidades.MsgError(resultado);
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
                Utilidades.MsgError(ex.Message);
            }
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Seguro que desea eliminar lo(s) usuario(s)", "Eliminar Usuario", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No) return;

                bool huboCambios = false;
                foreach (DataGridViewRow row in DgvListado.Rows)
                {
                    if (Convert.ToBoolean(row.Cells["Seleccionar"].Value))
                    {
                        int id = Convert.ToInt32(row.Cells["ID"].Value);
                        string nombre = row.Cells["Nombre"].Value.ToString();

                        string resultado = NUsuario.Eliminar(id);

                        if (resultado == "OK")
                        {
                            huboCambios = true;
                            Utilidades.MsgOk($"El usuario {nombre} se ha eliminado correctamente");
                        }
                        else
                        {
                            Utilidades.MsgError(resultado);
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
                Utilidades.MsgError(ex.Message);
            }
        }
    }
}
