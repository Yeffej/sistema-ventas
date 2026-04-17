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
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void BtnIngresar_Click(object sender, EventArgs e)
        {
            DataTable loginResultado = NUsuario.Login(TxtEmail.Text.Trim().ToLower(), TxtClave.Text.Trim());

            if (loginResultado.Rows.Count < 1)
            {
                Utilidades.MsgError("Email o clave incorrectas", "Acceso al sistema");
                return;
            }

            DataRow data = loginResultado.Rows[0];
            if (data.IsNull(4) || Convert.ToBoolean(data[4]) == false)
            {
                Utilidades.MsgError("Usuario inactivo", "Acceso al sistema");
                return;
            }

            FrmPrincipal frmPrincipal = new FrmPrincipal();
            Sesion sesion = new Sesion
            {
                IdUsuario = Convert.ToInt32(data[0]),
                IdRol = Convert.ToInt32(data[1]),
                Rol = Convert.ToString(data[2]),
                Nombre = Convert.ToString(data[3]),
                Estado = Convert.ToBoolean(data[4])
            };
            frmPrincipal.UsuarioLogueado = sesion;
            frmPrincipal.Show();
            this.Hide();
        }

        private void BtnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmLogin_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }
    }
}
