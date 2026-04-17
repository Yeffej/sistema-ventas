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
    public class DUsuario
    {
        public static DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("usuario_listar", conexion);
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

        // Filtrar usuarios en base a un valor.
        public static DataTable Buscar(string valor)
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("usuario_buscar", conexion);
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

        public static string Insertar(Usuario usuario)
        {
            string respuesta;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("usuario_insertar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@idrol", SqlDbType.Int).Value = usuario.IdRol;
                cmd.Parameters.Add("@nombre", SqlDbType.VarChar).Value = usuario.Nombre;
                cmd.Parameters.Add("@tipo_documento", SqlDbType.VarChar).Value = usuario.TipoDocumento;
                cmd.Parameters.Add("@num_documento", SqlDbType.VarChar).Value = usuario.NumDocumento;
                cmd.Parameters.Add("@direccion", SqlDbType.VarChar).Value = usuario.Direccion;
                cmd.Parameters.Add("@telefono", SqlDbType.VarChar).Value = usuario.Telefono;
                cmd.Parameters.Add("@email", SqlDbType.VarChar).Value = usuario.Email;
                cmd.Parameters.Add("@clave", SqlDbType.VarChar).Value = usuario.Clave;

                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo insertar el usuario";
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

        public static string Actualizar(Usuario usuario)
        {
            string respuesta;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("usuario_actualizar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@idusuario", SqlDbType.Int).Value = usuario.IdUsuario;
                cmd.Parameters.Add("@idrol", SqlDbType.Int).Value = usuario.IdRol;
                cmd.Parameters.Add("@nombre", SqlDbType.VarChar).Value = usuario.Nombre;
                cmd.Parameters.Add("@tipo_documento", SqlDbType.VarChar).Value = usuario.TipoDocumento;
                cmd.Parameters.Add("@num_documento", SqlDbType.VarChar).Value = usuario.NumDocumento;
                cmd.Parameters.Add("@direccion", SqlDbType.VarChar).Value = usuario.Direccion;
                cmd.Parameters.Add("@telefono", SqlDbType.VarChar).Value = usuario.Telefono;
                cmd.Parameters.Add("@email", SqlDbType.VarChar).Value = usuario.Email;
                cmd.Parameters.Add("@clave", SqlDbType.VarChar).Value = usuario.Clave;

                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo actualizar el usuario";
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

        public static string Activar(int idUsuario)
        {
            string respuesta;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("usuario_activar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@idusuario", SqlDbType.Int).Value = idUsuario;

                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo activar el usuario";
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

        public static string Desactivar(int idUsuario)
        {
            string respuesta;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("usuario_desactivar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@idusuario", SqlDbType.Int).Value = idUsuario;

                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo desactivar el usuario";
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

        public static string Eliminar(int idUsuario)
        {
            string respuesta;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("usuario_eliminar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@idusuario", SqlDbType.Int).Value = idUsuario;

                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo eliminar el usuario";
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

        public static bool Existe(string nombreUsuario)
        {
            bool result = false;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("usuario_existe", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@valor", SqlDbType.VarChar).Value = nombreUsuario;
                cmd.Parameters.Add("@existe", SqlDbType.Bit).Direction = ParameterDirection.Output;

                conexion.Open();
                cmd.ExecuteNonQuery();
                result = Convert.ToBoolean(cmd.Parameters["@existe"].Value);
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

            return result;
        }

        public static DataTable Login(string email, string clave)
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("usuario_login", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@email", SqlDbType.VarChar).Value = email;
                cmd.Parameters.Add("@clave", SqlDbType.VarChar).Value = clave;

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
