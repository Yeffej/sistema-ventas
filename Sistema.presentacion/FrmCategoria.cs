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

namespace Sistema.presentacion
{
    public partial class FrmCategoria : Form
    {

        private int id = 0;

        public FrmCategoria()
        {
            InitializeComponent();
        }

        #region Mis funciones
        private void Formato()
        {
            DgvListado.ColumnHeadersDefaultCellStyle.SelectionBackColor = SystemColors.Control;
            DgvListado.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DgvListado.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DgvListado.DefaultCellStyle.Padding = new Padding(0, 5, 0, 5);
            DgvListado.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            DgvListado.Columns[2].Width = 250;
            DgvListado.Columns[3].Width = 500;
            DgvListado.Columns[3].HeaderText = "Descripción";
            DgvListado.Columns[4].Width = 80;
        }

        private void EstadoInicial()
        {
            this.id = 0;
            ChkSeleccionar.Checked = false;
            BtnActivar.Visible = false;
            BtnDesactivar.Visible = false;
            BtnEliminar.Visible = false;
            BtnActualizar.Visible = false;
            BtnInsertar.Visible = true;

            DgvListado.Columns[0].Visible = false; // columna Seleccionar
            DgvListado.Columns[1].Visible = false; // columna ID

            TxtBuscar.Clear();
            TxtNombre.Clear();
            TxtDescripcion.Clear();
        }

        private void Listar()
        {
            try
            {
                DataTable data = NCategoria.Listar();
                DgvListado.DataSource = data;
                LblTotal.Text = "Total Registros: " + DgvListado.Rows.Count;
            }
            catch (Exception err)
            {
                Utilidades.MsgError(err.Message);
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

                DataTable data = NCategoria.Buscar(TxtBuscar.Text.Trim());
                DgvListado.DataSource = data;
            }
            catch (Exception err)
            {
                Utilidades.MsgError(err.Message);
            }
        }

        private void ListarConFormato()
        {
            this.Listar();
            this.Formato();
        }
        
        private void ListarConFormatoYVolverEstadoInicial()
        {
            this.Listar();
            this.Formato();
            this.EstadoInicial();
        }

        private void Activar()
        {
            try
            {
                DialogResult result = MessageBox.Show("Seguro que desea activar la(s) categoría(s)", "Activar Categoría", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes) 
                {
                    int codigoCategoria;
                    string Rpta;

                    foreach (DataGridViewRow row in DgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            codigoCategoria = Convert.ToInt32(row.Cells[1].Value);
                            Rpta = NCategoria.Activar(codigoCategoria);

                            if (Rpta == "OK")
                            {
                                Utilidades.MsgOk("Se activó el registro " + Convert.ToString(row.Cells[2].Value));
                            }
                            else
                            {
                                Utilidades.MsgError(Rpta);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Utilidades.MsgError(e.Message);
            }
        }

        private void Desactivar()
        {
            try
            {
                DialogResult result = MessageBox.Show("Seguro que desea desactivar la(s) categoría(s)", "Desactivar Categoría", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes) 
                {
                    int codigoCategoria;
                    string Rpta;

                    foreach (DataGridViewRow row in DgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            codigoCategoria = Convert.ToInt32(row.Cells[1].Value);
                            Rpta = NCategoria.Desactivar(codigoCategoria);

                            if (Rpta == "OK")
                            {
                                Utilidades.MsgOk("Se desactivó el registro " + Convert.ToString(row.Cells[2].Value));
                            }
                            else
                            {
                                Utilidades.MsgError(Rpta);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Utilidades.MsgError(e.Message);
            }
        }

        private void Eliminar()
        {
            try
            {
                DialogResult result = MessageBox.Show("Seguro que desea eliminar la(s) categoría(s)", "Eliminar Categoría", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes) 
                {
                    int codigoCategoria;
                    string Rpta;

                    foreach (DataGridViewRow row in DgvListado.Rows)
                    {
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            codigoCategoria = Convert.ToInt32(row.Cells[1].Value);
                            Rpta = NCategoria.Eliminar(codigoCategoria);

                            if (Rpta == "OK")
                            {
                                Utilidades.MsgOk("Se eliminó el registro " + Convert.ToString(row.Cells[2].Value));
                            }
                            else
                            {
                                Utilidades.MsgError(Rpta);
                            }
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Utilidades.MsgError(e.Message);
            }
        }

        private void Insertar()
        {
            if (TxtNombre.Text.Length < 1)
            {
                Utilidades.MsgError("Por favor complente los campos obligatorios. Nombre esta vacío");
                return;
            }

            Categoria categoria = new Categoria();
            categoria.Nombre = TxtNombre.Text.Trim().ToUpper();
            categoria.Descripcion = TxtDescripcion.Text.Trim();

            try
            {
                string resultado = NCategoria.Insertar(categoria);

                if (resultado != "OK")
                {
                    Utilidades.MsgError("Error al insertar categoría: " + resultado);
                }

                Utilidades.MsgOk("La categoría se ha insertado correctamente");
                this.ListarConFormatoYVolverEstadoInicial();
                TabPrincipal.SelectedIndex = 0;
            }
            catch (Exception err)
            {
                Utilidades.MsgError(err.Message);
            }
        }
        
        private void Actualizar()
        {
            if (TxtNombre.Text.Length < 1)
            {
                Utilidades.MsgError("Por favor complente los campos obligatorios. Nombre esta vacío");
                return;
            }

            Categoria categoria = new Categoria();
            categoria.IdCategoria = id;
            categoria.Nombre = TxtNombre.Text.Trim().ToUpper();
            categoria.Descripcion = TxtDescripcion.Text.Trim();

            try
            {
                string resultado = NCategoria.Actualizar(categoria);

                if (resultado != "OK")
                {
                    Utilidades.MsgError("Error al Actualizar categoría: " + resultado);
                }

                Utilidades.MsgOk("La categoría se ha actualizado correctamente");
                this.ListarConFormatoYVolverEstadoInicial();
                TabPrincipal.SelectedIndex = 0;
            }
            catch (Exception err)
            {
                Utilidades.MsgError(err.Message);
            }
        }
        #endregion

        private void FrmCategoria_Load(object sender, EventArgs e)
        {
            this.ListarConFormato();
            this.EstadoInicial();
        }

        private void BtnInsertar_Click(object sender, EventArgs e)
        {
            this.Insertar();
        }

        private void DgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == DgvListado.Columns["Seleccionar"].Index)
            {
                DataGridViewCheckBoxCell chk = (DataGridViewCheckBoxCell) DgvListado.Rows[e.RowIndex].Cells["Seleccionar"];
                chk.Value = !Convert.ToBoolean(chk.Value);
            }
        }

        private void BtnActivar_Click(object sender, EventArgs e)
        {
            this.Activar();
            this.ListarConFormatoYVolverEstadoInicial();
        }

        private void BtnDesactivar_Click(object sender, EventArgs e)
        {
            this.Desactivar();
            this.ListarConFormatoYVolverEstadoInicial();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            this.Eliminar();
            this.ListarConFormatoYVolverEstadoInicial();
        }

        private void ChkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            BtnActivar.Visible = ChkSeleccionar.Checked;
            BtnDesactivar.Visible = ChkSeleccionar.Checked;
            BtnEliminar.Visible = ChkSeleccionar.Checked;
            DgvListado.Columns[0].Visible = ChkSeleccionar.Checked;
        }

        private void DgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                BtnInsertar.Visible = false;
                BtnActualizar.Visible = true;

                // Capturar los datos de la fila seleccionada.
                id = Convert.ToInt32(DgvListado.CurrentRow.Cells["ID"].Value);
                TxtNombre.Text = Convert.ToString(DgvListado.CurrentRow.Cells["Nombre"].Value);
                TxtDescripcion.Text = Convert.ToString(DgvListado.CurrentRow.Cells["Descripcion"].Value);

                TabPrincipal.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                Utilidades.MsgError(ex.Message);
            }
        }

        private void BtnActualizar_Click(object sender, EventArgs e)
        {
            this.Actualizar();
        }

        private void BtnCancelar_Click(object sender, EventArgs e)
        {
            this.ListarConFormatoYVolverEstadoInicial();
            TabPrincipal.SelectedIndex = 0;
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
            this.Formato();
        }
    }
}
