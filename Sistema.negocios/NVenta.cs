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
    public class NVenta
    {
        public static DataTable Listar()
        {
            return DVenta.Listar();
        }

        public static DataTable Buscar(string Valor)
        {
            return DVenta.Buscar(Valor);
        }

        public static DataTable ListarDetalle(int Id)
        {
            return DVenta.ListarDetalle(Id);
        }

        public static string Insertar(Venta venta)
        {
            return DVenta.Insertar(venta);
        }

        public static string Anular(int Id)
        {
            return DVenta.Anular(Id);
        }
    }
}
