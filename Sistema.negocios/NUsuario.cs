using Sistema.entidad;
using Sistemas.datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.negocios
{
    public class NUsuario
    {
        public static DataTable Listar()
        {
            return DUsuario.Listar();
        }

        public static DataTable Buscar(string valor)
        {
            return DUsuario.Buscar(valor);
        }

        //private static void RevisarCamposObligatorios(Articulo usuario)
        //{
        //    if (articulo == null) throw new ArgumentException("Error: el Articulo es nulo o se encuentra vacío");
        //    if (articulo.Nombre.Length < 1) throw new ArgumentException("Error: nombre del articulo se encuentra vacío");
        //    if (articulo.IdCategoria < 1) throw new ArgumentException("Error: IdCategoria del articulo es invalido (igual o menor a cero)");
        //}

        public static string Insertar(Usuario usuario)
        {
            return DUsuario.Insertar(usuario);
        }

        public static string Actualizar(Usuario usuario)
        {
            return DUsuario.Actualizar(usuario);
        }

        public static string Activar(int idUsuario)
        {
            return DUsuario.Activar(idUsuario);
        }

        public static string Desactivar(int idUsuario)
        {
            return DUsuario.Desactivar(idUsuario);
        }

        public static string Eliminar(int idUsuario)
        {
            return DUsuario.Eliminar(idUsuario);
        }

        public static DataTable Login(string email, string clave)
        {
            return DUsuario.Login(email, clave);
        }
    }
}
