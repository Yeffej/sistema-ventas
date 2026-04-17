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
    public class NArticulo
    {
        public static DataTable Listar()
        {
            return DArticulo.Listar();
        }

        public static DataTable Buscar(string valor)
        {
            return DArticulo.Buscar(valor);
        }

        public static DataTable BuscarCodigo(string valor)
        {
            return DArticulo.BuscarCodigo(valor);
        }

        public static DataTable BuscarCodigoVenta(string valor)
        {
            return DArticulo.BuscarCodigoVenta(valor);
        }

        public static DataTable BuscarVenta(string valor)
        {
            return DArticulo.BuscarVenta(valor);
        }

        private static void RevisarCamposObligatorios(Articulo articulo)
        {
            if (articulo == null) throw new ArgumentException("Error: el Articulo es nulo o se encuentra vacío");
            if (articulo.Nombre.Length < 1) throw new ArgumentException("Error: nombre del articulo se encuentra vacío");
            if (articulo.IdCategoria < 1) throw new ArgumentException("Error: IdCategoria del articulo es invalido (igual o menor a cero)");
        }

        public static string Insertar(Articulo articulo)
        {
            RevisarCamposObligatorios(articulo);
            if (DArticulo.Existe(articulo.Nombre))
            {
                throw new ArgumentException("Error: El artículo que intenta intenta ingresar ya existe");
            }

            return DArticulo.Insertar(articulo);
        }

        public static string Actualizar(Articulo articulo)
        {
            if (articulo.IdArticulo < 1) throw new ArgumentException("Error: ID del artículo es invalido (igual o menor a cero)");
            RevisarCamposObligatorios(articulo);
            //if (DArticulo.Existe(articulo.Nombre))
            //{
            //    throw new ArgumentException($"Error: No puede nombrar este artículo '{articulo.Nombre}' ya que existe un artículo con el mismo");
            //}

            return DArticulo.Actualizar(articulo);
        }

        public static string Activar(int idArticulo)
        {
            return DArticulo.Activar(idArticulo);
        }

        public static string Desactivar(int idArticulo)
        {
            return DArticulo.Desactivar(idArticulo);
        }

        public static string Eliminar(int idArticulo)
        {
            return DArticulo.Eliminar(idArticulo);
        }

        public static DataTable ListarCategorias()
        {
            return DArticulo.ListarCategorias();
        }

    }
}
