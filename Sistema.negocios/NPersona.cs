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
    public class NPersona
    {
        public static DataTable Listar()
        {
            return DPersona.Listar();
        }
        public static DataTable ListarProveedores()
        {
            return DPersona.ListarProveedores();
        }
        public static DataTable ListarClientes()
        {
            return DPersona.ListarClientes();
        }

        public static DataTable Buscar(string valor)
        {
            return DPersona.Buscar(valor);
        }

        public static DataTable BuscarProveedores(string valor)
        {
            return DPersona.BuscarProveedores(valor);
        }

        public static DataTable BuscarClientes(string valor)
        {
            return DPersona.BuscarClientes(valor);
        }

        public static string Insertar(Persona persona)
        {
            return DPersona.Insertar(persona);
        }

        public static string Actualizar(Persona persona)
        {
            return DPersona.Actualizar(persona);
        }

        public static string Eliminar(int idPersona)
        {
            return DPersona.Eliminar(idPersona);
        }
    }
}
