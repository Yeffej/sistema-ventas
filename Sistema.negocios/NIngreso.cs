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
    public class NIngreso
    {
        public static DataTable Listar()
        {
            return DIngreso.Listar();
        }

        public static DataTable Buscar(string Valor)
        {
            return DIngreso.Buscar(Valor);
        }

        public static DataTable ListarDetalle(int Id)
        {
            return DIngreso.ListarDetalle(Id);
        }

        public static string Insertar(Ingreso ingreso)
        {
            return DIngreso.Insertar(ingreso);
        }

        public static string Anular(int Id)
        {
            return DIngreso.Anular(Id);
        }
    }
}
