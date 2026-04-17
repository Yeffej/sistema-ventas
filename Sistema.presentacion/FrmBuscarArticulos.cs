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
    public partial class FrmBuscarArticulos : Form
    {
        public int Id { get; private set; }
        public string Codigo { get; private set; }
        public string Nombre { get; private set; }
        public decimal Precio { get; private set; }
        public int Stock { get; private set; }

        private bool busquedaVentas;

        public FrmBuscarArticulos(bool busquedaVentas = false)
        {
            InitializeComponent();
            this.busquedaVentas = busquedaVentas;
        }

        #region Mis Funciones
        private void Formato()
        {
            DgvListado.ColumnHeadersDefaultCellStyle.SelectionBackColor = SystemColors.Control;
            DgvListado.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            DgvListado.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            DgvListado.DefaultCellStyle.Padding = new Padding(0, 5, 0, 5);
            DgvListado.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;

            DgvListado.Columns[0].Visible = false;
            DgvListado.Columns[1].Visible = false;
            DgvListado.Columns[2].Width = 150;
            DgvListado.Columns[3].Width = 100;
            DgvListado.Columns[3].HeaderText = "Código";
            DgvListado.Columns[4].Width = 150;
            DgvListado.Columns[5].Width = 150;
            DgvListado.Columns[5].HeaderText = "Precio de Venta";
            DgvListado.Columns[6].Width = 80;
            DgvListado.Columns[7].Width = 300;
            DgvListado.Columns[8].Width = 150;
            DgvListado.Columns[9].Width = 70;
        }


        private void Listar()
        {
            try
            {
                if (busquedaVentas)
                {
                    DgvListado.DataSource = NArticulo.BuscarVenta("");
                }
                else
                {
                    DgvListado.DataSource = NArticulo.Listar();
                }
                LblTotal.Text = "Total de Registros: " + Convert.ToString(DgvListado.Rows.Count);
            }
            catch (Exception ex)
            {
                MsgError(ex.Message);
            }
        }

        //Listar las categorias
        private void Buscar()
        {
            try
            {
                if (TxtBuscar.Text.Length < 1)
                {
                    this.Listar();
                    return;
                }

                if (busquedaVentas)
                {
                    DgvListado.DataSource = NArticulo.BuscarVenta(TxtBuscar.Text.Trim());
                }
                else
                {
                    DgvListado.DataSource = NArticulo.Buscar(TxtBuscar.Text.Trim());
                }
            }
            catch (Exception ex)
            {
                MsgError(ex.Message);
            }
        }

        #endregion

        private void FrmBuscarArticulos_Load(object sender, EventArgs e)
        {
            this.Listar();
            this.Formato();
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
            this.Formato();
        }

        private void DgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.Id = Convert.ToInt32(DgvListado.CurrentRow.Cells["ID"].Value);
                this.Codigo = Convert.ToString(DgvListado.CurrentRow.Cells["Codigo"].Value);
                this.Nombre = Convert.ToString(DgvListado.CurrentRow.Cells["Nombre"].Value);
                this.Precio = Convert.ToDecimal(DgvListado.CurrentRow.Cells["Precio_Venta"].Value);
                this.Stock = Convert.ToInt32(DgvListado.CurrentRow.Cells["Stock"].Value);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MsgError(ex.Message);

            }
        }
    }
}
