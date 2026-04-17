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
    public partial class FrmBuscarPersona : Form
    {
        private TipoPersona tipoPersona;
        public int Id { get; private set; }
        public string Nombre { get; private set; }

        public FrmBuscarPersona(TipoPersona tipo)
        {
            InitializeComponent();

            this.tipoPersona = tipo;
            switch (tipoPersona)
            {
                case TipoPersona.Proveedor:
                    this.Text = "Buscar Proveedores";
                    break;

                case TipoPersona.Cliente:
                    this.Text = "Buscar Clientes";
                    break;

                default:
                    this.Text = "Buscar Personas";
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

            DgvListado.Columns[0].Visible = false;
            DgvListado.Columns[1].Visible = false;
            DgvListado.Columns[2].Width = 100;
            DgvListado.Columns[3].Width = 180;
            DgvListado.Columns[3].HeaderText = "Tipo Documento";
            DgvListado.Columns[4].Width = 180;
            DgvListado.Columns[4].HeaderText = "Número Documento";
            DgvListado.Columns[5].Width = 130;
            DgvListado.Columns[5].HeaderText = "Dirección";
            DgvListado.Columns[6].Width = 150;
            DgvListado.Columns[6].HeaderText = "Teléfono";
            DgvListado.Columns[7].Width = 150;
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

        #endregion

        private void FrmBuscarPersona_Load(object sender, EventArgs e)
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
                this.Nombre = Convert.ToString(DgvListado.CurrentRow.Cells["Nombre"].Value);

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
