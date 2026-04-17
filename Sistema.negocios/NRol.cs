using Sistemas.datos;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.negocios
{
    public class NRol
    {
        public static DataTable Listar()
        {
            return DRol.Listar();
        }
    }
}
