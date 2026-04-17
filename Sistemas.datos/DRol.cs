using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistemas.datos
{
    public class DRol
    {
        public static DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("rol_listar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                conexion.Open();
                SqlDataReader result = cmd.ExecuteReader();
                dt.Load(result);
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if (conexion != null && conexion.State != ConnectionState.Closed)
                {
                    conexion.Close();
                }
            }

            return dt;
        }

    }
}
