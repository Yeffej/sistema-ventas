using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.presentacion
{
    public class Utilidades
    {
        public enum TipoPersona
        {
            Proveedor,
            Cliente
        }

        public static void MsgError(string msg, string title = "Sistema de Ventas")
        {
            MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        public static void MsgOk(string msg, string title = "Sistema de Ventas")
        {
            MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void MsgAdvertencia(string msg, string title = "Sistema de Ventas")
        {
            MessageBox.Show(msg, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
