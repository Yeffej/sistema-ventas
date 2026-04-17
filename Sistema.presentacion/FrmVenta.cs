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
    public partial class FrmVenta : Form
    {
        private DataTable DtDetalle = new DataTable();
        private decimal total = 0;

        public FrmVenta()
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

            DgvListado.Columns[2].Width = 140;
            DgvListado.Columns[3].Width = 100;
            DgvListado.Columns[4].Width = 110;
            DgvListado.Columns[4].HeaderText = "Comprobante";
            DgvListado.Columns[5].Width = 70;
            DgvListado.Columns[5].HeaderText = "Serie";
            DgvListado.Columns[6].Width = 70;
            DgvListado.Columns[6].HeaderText = "Numero";
            DgvListado.Columns[7].Width = 80;
            DgvListado.Columns[8].Width = 100;
            DgvListado.Columns[9].Width = 100;
            DgvListado.Columns[10].Width = 100;
        }

        private void EstadoInicial()
        {
            BtnAnular.Visible = false;
            ChkSeleccionar.Checked = false;
            DgvListado.Columns[0].Visible = false;
            DgvListado.Columns[1].Visible = false;

            TxtBuscar.Clear();
            TxtId.Clear();
            TxtIdCliente.Clear();
            TxtNombreCliente.Clear();
            TxtImpuesto.Text = "0.18";
            TxtSerieComprobante.Clear();
            TxtNumComprobante.Clear();
            TxtCodigoArticulo.Clear();
            DtDetalle.Clear();

            this.total = 0;
            TxtSubTotal.Text = "$0.00";
            TxtTotalImpuesto.Text = "$0.00";
            TxtTotal.Text = "$0.00";

            CboComprobante.SelectedIndex = 0;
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
                DgvListado.DataSource = NVenta.Listar();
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

                DataTable data = NVenta.Buscar(TxtBuscar.Text.Trim());
                DgvListado.DataSource = data;
            }
            catch (Exception err)
            {
                Utilidades.MsgError(err.Message);
            }
        }

        private bool RevisarCamposObligatorios(bool actualizar = false)
        {
            if (TxtNombreCliente.Text.Length < 1 || TxtIdCliente.Text.Length < 1)
            {
                Utilidades.MsgError("El campo Cliente es obligatorio y se encuentra vacío. Complete este campo para poder continuar");
                return false;
            }

            if (CboComprobante.Text == string.Empty || TxtNumComprobante.Text.Length < 1 || TxtSerieComprobante.Text.Length < 1)
            {
                Utilidades.MsgError("El campo Comprobante es obligatorio y se encuentra vacío. Complete este campo para poder continuar");
                return false;
            }

            if (DtDetalle.Rows.Count < 1)
            {
                Utilidades.MsgError("El campo Detalle es obligatorio y se encuentra vacío. Debe agregar al menos un articulo para poder continuar");
                return false;
            }

            return true;
        }

        private void CrearTabla()
        {
            DtDetalle.Columns.Add("idarticulo", System.Type.GetType("System.Int32"));
            DtDetalle.Columns.Add("codigo", System.Type.GetType("System.String"));
            DtDetalle.Columns.Add("articulo", System.Type.GetType("System.String"));
            DtDetalle.Columns.Add("stock", System.Type.GetType("System.String"));
            DtDetalle.Columns.Add("cantidad", System.Type.GetType("System.Int32"));
            DtDetalle.Columns.Add("precio", System.Type.GetType("System.Decimal"));
            DtDetalle.Columns.Add("importe", System.Type.GetType("System.Decimal"));
            DtDetalle.Columns.Add("descuento", System.Type.GetType("System.Decimal"));
            // anadir a su DataGridView
            DgvDetalle.DataSource = DtDetalle;

            DgvDetalle.Columns[0].Visible = false;
            DgvDetalle.Columns[1].Width = 100;
            DgvDetalle.Columns[1].HeaderText = "CODIGO";
            DgvDetalle.Columns[2].Width = 250;
            DgvDetalle.Columns[2].HeaderText = "ARTICULO";
            DgvDetalle.Columns[3].Width = 100;
            DgvDetalle.Columns[3].HeaderText = "STOCK";
            DgvDetalle.Columns[4].Width = 150;
            DgvDetalle.Columns[4].HeaderText = "CANTIDAD";
            DgvDetalle.Columns[5].Width = 120;
            DgvDetalle.Columns[5].HeaderText = "PRECIO";
            DgvDetalle.Columns[6].Width = 120;
            DgvDetalle.Columns[6].HeaderText = "IMPORTE";
            DgvDetalle.Columns[7].Width = 120;
            DgvDetalle.Columns[7].HeaderText = "DESCUENTO";

            DgvDetalle.Columns[1].ReadOnly = true;
            DgvDetalle.Columns[2].ReadOnly = true;
            DgvDetalle.Columns[3].ReadOnly = true;
            DgvDetalle.Columns[6].ReadOnly = true;
        }

        private void AgregarDetalle(int IdArticulo, string Codigo, string Nombre, decimal Precio, int Stock)
        {
            bool Agregar = true;
            foreach (DataRow Fila in DtDetalle.Rows)
            {
                if (Convert.ToInt32(Fila["idarticulo"]) == IdArticulo)
                {
                    Agregar = false;
                    Utilidades.MsgError("El artículo ya ha sido agregado");
                }
            }

            if (Agregar)
            {
                DataRow Fila = DtDetalle.NewRow();
                Fila["idarticulo"] = IdArticulo;
                Fila["codigo"] = Codigo;
                Fila["articulo"] = Nombre;
                Fila["stock"] = Stock;
                Fila["cantidad"] = 1;
                Fila["precio"] = Precio;
                Fila["importe"] = Precio;
                Fila["descuento"] = 0;
                DtDetalle.Rows.Add(Fila);

                CalcularTotales();
            }
        }

        private void CalcularTotales()
        {
            decimal SubTotal = 0;
            decimal Total = 0;

            if (DtDetalle.Rows.Count > 0)
            {
                foreach (DataRow Fila in DtDetalle.Rows)
                {
                    Total += Convert.ToDecimal(Fila["importe"]) - Convert.ToDecimal(Fila["descuento"]);
                }

                SubTotal = Total / (1 + Convert.ToDecimal(TxtImpuesto.Text));
            }

            // preservamos el total en una variable global, ya que al darle formato al textbox de total,
            // se pierde el valor numerico y se convierte en un string con formato moneda, lo que ocasionaria un error al intentar convertirlo a decimal
            this.total = Total;
            TxtSubTotal.Text = SubTotal.ToString("C2");
            TxtTotal.Text = Total.ToString("C2");
            TxtTotalImpuesto.Text = (Total - SubTotal).ToString("C2");
        }
        #endregion

        private void FrmVenta_Load(object sender, EventArgs e)
        {
            this.Listar();
            this.CrearTabla();
            this.Formato();
            this.EstadoInicial();
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
            this.Formato();
        }

        private void ChkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            BtnAnular.Visible = ChkSeleccionar.Checked;
            DgvListado.Columns[0].Visible = ChkSeleccionar.Checked;
        }

        private void BtnAnular_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Seguro que desea anular lo(s) venta(s)", "Anular Venta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No) return;

                bool huboCambios = false;
                foreach (DataGridViewRow row in DgvListado.Rows)
                {
                    if (Convert.ToBoolean(row.Cells["Seleccionar"].Value))
                    {
                        int id = Convert.ToInt32(row.Cells["ID"].Value);
                        string nombre = row.Cells["CLIENTE"].Value.ToString();
                        string numComprobante = row.Cells["Num_Comprobante"].Value.ToString();

                        string resultado = NVenta.Anular(id);

                        if (resultado == "OK")
                        {
                            huboCambios = true;
                            Utilidades.MsgOk($"El venta {nombre} - {numComprobante} se ha anulado correctamente");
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

        private void DgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (DgvListado.Columns["Seleccionar"].Index == e.ColumnIndex)
            {
                DataGridViewRow currentRow = DgvListado.Rows[e.RowIndex];
                currentRow.Cells["Seleccionar"].Value = !Convert.ToBoolean(currentRow.Cells["Seleccionar"].Value);
            }
        }

        private void BtnBuscarCliente_Click(object sender, EventArgs e)
        {
            FrmBuscarPersona frm = new FrmBuscarPersona(Utilidades.TipoPersona.Cliente);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                TxtIdCliente.Text = frm.Id.ToString();
                TxtNombreCliente.Text = frm.Nombre;
            }
        }

        private void TxtCodigoArticulo_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                try
                {
                    DataTable DtResultado = new DataTable();
                    DtResultado = NArticulo.BuscarCodigoVenta(TxtCodigoArticulo.Text.Trim());
                    if (DtResultado.Rows.Count > 0)
                    {
                        AgregarDetalle(
                            Convert.ToInt32(DtResultado.Rows[0][0]),
                            Convert.ToString(DtResultado.Rows[0][1]),
                            Convert.ToString(DtResultado.Rows[0][2]),
                            Convert.ToDecimal(DtResultado.Rows[0][3]),
                            Convert.ToInt32(DtResultado.Rows[0][4])
                        );
                        TxtCodigoArticulo.Clear();
                    }
                    else
                    {
                        Utilidades.MsgError("No existe artículo con ese codigo de barras");
                    }
                }
                catch (Exception ex)
                {
                    Utilidades.MsgError(ex.Message);
                }
            }
        }

        private void BtnVerArticulos_Click(object sender, EventArgs e)
        {
            FrmBuscarArticulos frm = new FrmBuscarArticulos(true);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                this.AgregarDetalle(
                    frm.Id,
                    frm.Codigo,
                    frm.Nombre,
                    frm.Precio,
                    frm.Stock
                );

            }
        }

        private void DgvDetalle_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataRow Fila = DtDetalle.Rows[e.RowIndex];
            decimal Precio = Convert.ToDecimal(Fila["precio"]);
            int Cantidad = Convert.ToInt32(Fila["cantidad"]);
            Fila["importe"] = Precio * Cantidad;
            CalcularTotales();
        }

        private void DgvDetalle_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            this.CalcularTotales();
        }


        private void BtnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RevisarCamposObligatorios()) return;
                Venta venta = new Venta();
                venta.IdCliente = Convert.ToInt32(TxtIdCliente.Text);
                FrmPrincipal frm = this.MdiParent as FrmPrincipal;
                venta.IdUsuario = frm.UsuarioLogueado.IdUsuario;
                venta.TipoComprobante = CboComprobante.Text.Trim();
                venta.SerieComprobante = TxtSerieComprobante.Text.Trim();
                venta.NumComprobante = TxtNumComprobante.Text.Trim();
                venta.Impuesto = Convert.ToDecimal(TxtImpuesto.Text);
                venta.Total = this.total;
                venta.Detalles = this.DtDetalle;

                string resultado = NVenta.Insertar(venta);

                if (resultado == "OK")
                {
                    Utilidades.MsgOk("El venta se ha insertado correctamente");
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

        private void BtnCerrarDetalle_Click(object sender, EventArgs e)
        {
            PanelDetalleVenta.Visible = false;
        }

        private void DgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                int id = Convert.ToInt32(DgvListado.CurrentRow.Cells["ID"].Value);
                DgvMostrarDetalles.DataSource = NVenta.ListarDetalle(id);
                DgvDetalle.Columns[0].Visible = false;
                DgvDetalle.Columns[1].Width = 80;
                DgvDetalle.Columns[2].Width = 200;
                DgvDetalle.Columns[3].Width = 80;
                DgvDetalle.Columns[4].Width = 80;
                DgvDetalle.Columns[5].Width = 80;

                decimal subtotal, total;
                total = Convert.ToDecimal(DgvListado.CurrentRow.Cells["Total"].Value);
                subtotal = total / (1 + Convert.ToDecimal(DgvListado.CurrentRow.Cells["Impuesto"].Value));
                TxtSubTotalDetalle.Text = subtotal.ToString("C2");
                TxtTotalImpuestoDetalle.Text = (total - subtotal).ToString("C2");
                TxtTotalDetalle.Text = total.ToString("C2");
                PanelDetalleVenta.Visible = true;
            }
            catch (Exception ex)
            {

                Utilidades.MsgError(ex.Message);
            }
        }
    }
}
