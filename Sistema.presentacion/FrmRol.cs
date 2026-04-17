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
    public partial class FrmRol : Form
    {
        public FrmRol()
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

            DgvListado.Columns[0].Visible = false;
            DgvListado.Columns[1].Width = 100;
            DgvListado.Columns[1].HeaderText = "Nombre";
        }

        private void Listar()
        {
            try
            {
                DgvListado.DataSource = NRol.Listar();
            }
            catch (Exception ex)
            {
                Utilidades.MsgError(ex.Message);
            }
        }
        #endregion

        private void FrmRol_Load(object sender, EventArgs e)
        {
            this.Listar();
            this.Formato();
        }
    }
}
