using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace Sistemas.datos
{
    public class Conexion
    {
        string servidor;
        string basedatos;
        string usuario;
        string clave;
        bool seguridad;
        static Conexion conn;

        private Conexion() {
            //servidor = "LAB3A-01";
            //basedatos = "bd_sistema";
            //usuario = "sa";
            //clave = "";
            //seguridad = true; // siempre true porque usaremos windows auth.

            servidor = "DESKTOP-6ERMF3D\\SQLEXPRESS";
            basedatos = "bdsistemaIEESL";
            usuario = "sa";
            clave = "";
            seguridad = true;
        }

        public SqlConnection CrearConexion()
        {
            SqlConnection cadena = new SqlConnection();
            try
            {
                cadena.ConnectionString = $"Server={servidor};Database={basedatos};";
                if (seguridad)
                {
                    cadena.ConnectionString += "Integrated Security = SSPI";
                }
                else {
                    cadena.ConnectionString += $"User Id={usuario};Password={clave};";
                }
            }
            catch (Exception err) {
                cadena = null;
                throw err;
            }

            return cadena;
        }

        public static Conexion ObtenerInstancia() {
            if (conn == null) { 
                conn = new Conexion();
            }

            return conn; 
        }

    }
}
