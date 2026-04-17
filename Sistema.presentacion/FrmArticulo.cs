using BarcodeLib;
using Sistema.entidad;
using Sistema.negocios;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.presentacion
{
    public partial class FrmArticulo : Form
    {
        private int id = 0;
        private string imgOrigen;
        private string imgCargada;

        public FrmArticulo()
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

            DgvListado.Columns[3].Width = 150;
            DgvListado.Columns[4].Width = 100;
            DgvListado.Columns[4].HeaderText = "Código";
            DgvListado.Columns[5].Width = 150;
            DgvListado.Columns[6].Width = 150;
            DgvListado.Columns[6].HeaderText = "Precio de Venta";
            DgvListado.Columns[7].Width = 80;
            DgvListado.Columns[8].Width = 300;
            DgvListado.Columns[9].Width = 150;
            DgvListado.Columns[10].Width = 70;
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

            TxtNombre.Clear();
            TxtBuscar.Clear();
            TxtCodigo.Clear();
            TxtDescripcion.Clear();
            NudPrecioVenta.Value = 0;
            NudStock.Value = 0;

            try
            {
                CboCategorias.SelectedIndex = 0;
            }
            catch (Exception)
            {
                Utilidades.MsgAdvertencia("No hay ninguna categoría en la base de datos");
            }

            imgCargada = null;
            imgOrigen = null;
            PbImagen.Image = null;
            TxtImagen.Text = null;

            PbCodigo.Image = null;
        }

        private void RefrescarApp()
        {
            this.Listar();
            this.ListarCategorias();
            this.Formato();
            this.EstadoInicial();
        }

        private void Listar()
        {
            try
            {
                DgvListado.DataSource = NArticulo.Listar();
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

                DataTable data = NArticulo.Buscar(TxtBuscar.Text.Trim());
                DgvListado.DataSource = data;
            }
            catch (Exception err)
            {
                Utilidades.MsgError(err.Message);
            }
        }

        private void ListarCategorias()
        {
            try
            {
                CboCategorias.DataSource = NArticulo.ListarCategorias();
                CboCategorias.DisplayMember = "nombre";
                CboCategorias.ValueMember = "idcategoria";
            }
            catch (Exception ex)
            {
                Utilidades.MsgError(ex.Message);
            }
        }

        private bool RevisarCamposObligatorios()
        {
            if (TxtNombre.Text.Length < 1) {
                Utilidades.MsgError("El campo Nombre es obligatorio y se encuentra vacío. Complete este campo para poder continuar");
                return false;
            }

            if (CboCategorias.SelectedValue == null) {
                Utilidades.MsgError("El campo Categoría es obligatorio y se encuentra vacío. Complete este campo para poder continuar");
                return false;
            }

            if (TxtCodigo.Text.Length < 1) 
            {
                Utilidades.MsgError("El campo Código es obligatorio y se encuentra vacío. Complete este campo para poder continuar");
                return false;
            }

            if (NudPrecioVenta.Value < 0) {
                Utilidades.MsgError("El campo Precio de Venta es obligatorio y es invalido. Este campo debe ser mayor o igual a cero");
                return false;
            }

            if (NudStock.Value < 0) {
                Utilidades.MsgError("El campo Stock es obligatorio y es invalido. Este campo debe ser mayor o igual a cero");
                return false;
            }

            return true;
        }

        private string GuardarImagen(string nombreImagen)
        {
            try
            {
                if (!File.Exists(imgOrigen)) { return ""; }

                // obtener app data folder
                string appFolder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "SistemaIEESL"
                );

                // si el directorio no existe crealo
                if (!Directory.Exists(appFolder))
                {
                    Directory.CreateDirectory(appFolder);
                }

                // crea la dirección de destino
                nombreImagen = nombreImagen + Path.GetExtension(imgOrigen);
                string destino = Path.Combine(appFolder, nombreImagen);

                // guardar imagen en la dirección de destino
                File.Copy(imgOrigen, destino, true);

                return destino;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        private void CargarImagen(string rutaImagen)
        {
            try
            {
                if(!File.Exists(rutaImagen)) { return; }
                FileStream imagen = File.OpenRead(rutaImagen);
                PbImagen.Image = Image.FromStream(imagen);
                imagen.Close();
                PbImagen.SizeMode = PictureBoxSizeMode.StretchImage;
                TxtImagen.Text = rutaImagen;

            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        #endregion

        private void FrmArticulo_Load(object sender, EventArgs e)
        {
            this.Listar();
            this.ListarCategorias();
            this.Formato();
            this.EstadoInicial();

        }

        private void BtnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                if (!RevisarCamposObligatorios()) return;
                Articulo articulo = new Articulo();
                articulo.Nombre = TxtNombre.Text.Trim().ToUpper();
                articulo.Descripcion = TxtDescripcion.Text.Trim();
                articulo.IdCategoria = Convert.ToInt32(CboCategorias.SelectedValue);
                articulo.Codigo = TxtCodigo.Text.Trim();
                articulo.PrecioVenta = NudPrecioVenta.Value;
                articulo.Stock = Convert.ToInt32(NudStock.Value);
                // guarda la imagen en el appDataFolder.
                 string destino = GuardarImagen(articulo.Nombre.Replace(' ', '_'));
                // inserta la ruta del guardado de la imagen en articulo.
                articulo.Imagen = destino;

                string resultado = NArticulo.Insertar(articulo);

                if (resultado == "OK") 
                {
                    Utilidades.MsgOk("El artículo se ha insertado correctamente");
                    this.RefrescarApp();
                    TabPrincipal.SelectedIndex = 0;
                } else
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
                if(!RevisarCamposObligatorios()) return;
                Articulo articulo = new Articulo();
                articulo.IdArticulo = this.id;
                articulo.Nombre = TxtNombre.Text.Trim().ToUpper();
                articulo.Descripcion = TxtDescripcion.Text.Trim();
                articulo.IdCategoria = Convert.ToInt32(CboCategorias.SelectedValue);
                articulo.Codigo = TxtCodigo.Text.Trim();
                articulo.PrecioVenta = NudPrecioVenta.Value;
                articulo.Stock = Convert.ToInt32(NudStock.Value);

                if (imgOrigen != null)
                {
                    // guarda la imagen en el appDataFolder.
                    string destino = GuardarImagen(articulo.Nombre.Replace(' ', '_'));
                    // inserta la ruta del guardado de la imagen en articulo.
                    articulo.Imagen = destino;
                }
                else
                {
                    articulo.Imagen = imgCargada;
                }

                string resultado = NArticulo.Actualizar(articulo);

                if (resultado == "OK")
                {
                    Utilidades.MsgOk("El artículo se ha actualizado correctamente");
                    this.RefrescarApp();
                    TabPrincipal.SelectedIndex = 0;
                } else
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

        private void BtnActivar_Click(object sender, EventArgs e)
        {
            try
            {
                DialogResult result = MessageBox.Show("Seguro que desea activar la(s) categoría(s)", "Activar Categoría", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No) return;

                bool huboCambios = false;
                foreach (DataGridViewRow row in DgvListado.Rows)
                {
                    if (Convert.ToBoolean(row.Cells["Seleccionar"].Value))
                    {
                        int id = Convert.ToInt32(row.Cells["ID"].Value);
                        string nombre = row.Cells["Nombre"].Value.ToString();
                        
                        string resultado = NArticulo.Activar(id);

                        if (resultado == "OK") 
                        {
                            huboCambios = true;
                            Utilidades.MsgOk($"El artículo {nombre} se ha activado correctamente");
                        } else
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
                DialogResult result = MessageBox.Show("Seguro que desea desactivar la(s) categoría(s)", "Activar Categoría", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No) return;
                
                bool huboCambios = false;
                foreach (DataGridViewRow row in DgvListado.Rows)
                {
                    if (Convert.ToBoolean(row.Cells["Seleccionar"].Value))
                    {
                        int id = Convert.ToInt32(row.Cells["ID"].Value);
                        string nombre = row.Cells["Nombre"].Value.ToString();

                        string resultado = NArticulo.Desactivar(id);

                        if (resultado == "OK")
                        {
                            huboCambios = true;
                            Utilidades.MsgOk($"El artículo {nombre} se ha desactivado correctamente");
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
                DialogResult result = MessageBox.Show("Seguro que desea eliminar la(s) categoría(s)", "Activar Categoría", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No) return;

                bool huboCambios = false;
                foreach (DataGridViewRow row in DgvListado.Rows)
                {
                    if (Convert.ToBoolean(row.Cells["Seleccionar"].Value))
                    {
                        int id = Convert.ToInt32(row.Cells["ID"].Value);
                        string nombre = row.Cells["Nombre"].Value.ToString();

                        string resultado = NArticulo.Eliminar(id);

                        if (resultado == "OK")
                        {
                            huboCambios = true;
                            Utilidades.MsgOk($"El artículo {nombre} se ha eliminado correctamente");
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
                this.id = Convert.ToInt32(DgvListado.CurrentRow.Cells["ID"].Value);

                TxtNombre.Text = Convert.ToString(DgvListado.CurrentRow.Cells["Nombre"].Value);
                TxtDescripcion.Text = Convert.ToString(DgvListado.CurrentRow.Cells["Descripcion"].Value);
                TxtCodigo.Text = Convert.ToString(DgvListado.CurrentRow.Cells["Codigo"].Value);
                string categoria = Convert.ToString(DgvListado.CurrentRow.Cells["Categoria"].Value);
                CboCategorias.SelectedIndex = CboCategorias.FindStringExact(categoria);
                NudPrecioVenta.Value = Convert.ToDecimal(DgvListado.CurrentRow.Cells["Precio_Venta"].Value);
                NudStock.Value = Convert.ToDecimal(DgvListado.CurrentRow.Cells["Stock"].Value);
                try
                {
                    imgCargada = Convert.ToString(DgvListado.CurrentRow.Cells["Imagen"].Value);
                    CargarImagen(imgCargada);
                }
                catch (Exception ex)
                {
                    Utilidades.MsgError(ex.Message);
                }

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
                DgvListado.Rows[e.RowIndex].Cells["Seleccionar"].Value = !Convert.ToBoolean(DgvListado.Rows[e.RowIndex].Cells["Seleccionar"].Value);
            }
        }

        private void BtnCargarImagen_Click(object sender, EventArgs e)
        {
            try
            {
                OpenFileDialog ofd = new OpenFileDialog();
                ofd.InitialDirectory = "C:\\";
                ofd.Filter = "Image Files (BMP, JPEG, PNG, GIF)|*.BMP;*.JPG;*.JPEG;*.PNG;*.GIF";
                ofd.RestoreDirectory = true;

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    // guardar ruta de origen
                    imgOrigen = ofd.FileName;

                    // Desplegar la imagen
                    PbImagen.Image = Image.FromFile(ofd.FileName);
                    PbImagen.SizeMode = PictureBoxSizeMode.StretchImage;
                    TxtImagen.Text = ofd.FileName.Substring(ofd.FileName.LastIndexOf("\\") + 1);
                }
            }
            catch (Exception ex)
            {
                Utilidades.MsgError(ex.Message);
            }
            
        }

        private void BtnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
            this.Formato();
        }

        private void BtnCodigoGenerar_Click(object sender, EventArgs e)
        {
            if (TxtCodigo.Text.Length < 3)
            {
                Utilidades.MsgAdvertencia("El Campo código debe tener una longitud de al menos 3 caracteres para ser generarado");
                return;
            }

            // generar codigo de barras usando BarcodeLib y cargar imagen en Picture Box
            Barcode barcode = new Barcode();
            Image img = barcode.Encode(TYPE.CODE128, TxtCodigo.Text);
            PbCodigo.Image = img;
            PbCodigo.SizeMode = PictureBoxSizeMode.StretchImage;
        }

        private void BtnCodigoDescargar_Click(object sender, EventArgs e)
        {
            if (PbCodigo.Image == null)
            {
                Utilidades.MsgAdvertencia("Debe generar el código antes de poder descargarlo");
                return;
            }

            try
            {
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "Imagenes (*.jpg)|*.jpg|Archivos PNG (*.png)|*.png"
                };
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    PbCodigo.Image.Save(sfd.FileName, ImageFormat.Jpeg);
                }

            }
            catch (Exception ex)
            {
                Utilidades.MsgError(ex.Message);
            }
        }
    }
}
