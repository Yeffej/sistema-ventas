using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistema.entidad
{
    public class Sesion
    {
        public int IdUsuario { get; set; }

        public int IdRol { get; set; }

        public string Rol { get; set; }

        public string Nombre { get; set; }

        public bool Estado { get; set; }

    }
}
