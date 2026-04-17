using Sistema.entidad;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sistemas.datos
{
    public class DPersona
    {
        public static DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("persona_listar", conexion);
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
        public static DataTable ListarProveedores()
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("persona_listar_proveedores", conexion);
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
        public static DataTable ListarClientes()
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("persona_listar_clientes", conexion);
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

        public static DataTable Buscar(string valor)
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("persona_buscar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@valor", SqlDbType.VarChar).Value = valor;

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
                if (conexion != null && conexion.State == ConnectionState.Closed)
                {
                    conexion.Close();
                }
            }

            return dt;
        }

        public static DataTable BuscarProveedores(string valor)
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("persona_buscar_proveedores", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@valor", SqlDbType.VarChar).Value = valor;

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
                if (conexion != null && conexion.State == ConnectionState.Closed)
                {
                    conexion.Close();
                }
            }

            return dt;
        }

        public static DataTable BuscarClientes(string valor)
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("persona_buscar_clientes", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@valor", SqlDbType.VarChar).Value = valor;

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
                if (conexion != null && conexion.State == ConnectionState.Closed)
                {
                    conexion.Close();
                }
            }

            return dt;
        }

        public static string Insertar(Persona persona)
        {
            string respuesta;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("persona_insertar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@tipo_persona", SqlDbType.VarChar).Value = persona.TipoPersona;
                cmd.Parameters.Add("@nombre", SqlDbType.VarChar).Value = persona.Nombre;
                cmd.Parameters.Add("@tipo_documento", SqlDbType.VarChar).Value = persona.TipoDocumento;
                cmd.Parameters.Add("@num_documento", SqlDbType.VarChar).Value = persona.NumDocumento;
                cmd.Parameters.Add("@direccion", SqlDbType.VarChar).Value = persona.Direccion;
                cmd.Parameters.Add("@telefono", SqlDbType.VarChar).Value = persona.Telefono;
                cmd.Parameters.Add("@email", SqlDbType.VarChar).Value = persona.Email;

                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo insertar la persona";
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

            return respuesta;
        }

        public static string Actualizar(Persona persona)
        {
            string respuesta;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("persona_actualizar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@idpersona", SqlDbType.Int).Value = persona.IdPersona;
                cmd.Parameters.Add("@tipo_persona", SqlDbType.VarChar).Value = persona.TipoPersona;
                cmd.Parameters.Add("@nombre", SqlDbType.VarChar).Value = persona.Nombre;
                cmd.Parameters.Add("@tipo_documento", SqlDbType.VarChar).Value = persona.TipoDocumento;
                cmd.Parameters.Add("@num_documento", SqlDbType.VarChar).Value = persona.NumDocumento;
                cmd.Parameters.Add("@direccion", SqlDbType.VarChar).Value = persona.Direccion;
                cmd.Parameters.Add("@telefono", SqlDbType.VarChar).Value = persona.Telefono;
                cmd.Parameters.Add("@email", SqlDbType.VarChar).Value = persona.Email;

                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo insertar la persona";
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

            return respuesta;
        }

        public static string Eliminar(int idPersona)
        {
            string respuesta;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("persona_eliminar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@idPersona", SqlDbType.Int).Value = idPersona;

                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo eliminar la persona";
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

            return respuesta;
        }
    }
}
