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
    public class DCategoria
    {
        public static DataTable Listar() {
            SqlDataReader resultado;
            DataTable tabla = new DataTable();
            SqlConnection conexion = new SqlConnection();

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("categoria_listar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                conexion.Open();
                resultado = cmd.ExecuteReader();
                tabla.Load(resultado);
            }
            catch (Exception ex) {
                throw ex;
            }
            finally
            {
                if (conexion.State != ConnectionState.Closed) {
                    conexion.Close();
                }
            }

            return tabla;
        }

        public static DataTable Buscar(string valor) {
            SqlDataReader resultado;
            DataTable tabla = new DataTable();
            SqlConnection conexion = new SqlConnection();

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("categoria_buscar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@valor", SqlDbType.VarChar).Value = valor;

                conexion.Open();
                resultado = cmd.ExecuteReader();
                tabla.Load(resultado);
            }
            catch (Exception ex) {
                throw ex;
            }
            finally
            {
                if (conexion.State != ConnectionState.Closed) {
                    conexion.Close();
                }
            }

            return tabla;
        }

        public static string Insertar(Categoria categoria) {
            string respuesta; 
            SqlConnection conexion = new SqlConnection();

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("categoria_insertar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@nombre", SqlDbType.VarChar, 50).Value = categoria.Nombre;
                cmd.Parameters.Add("@descripcion", SqlDbType.VarChar, 255).Value = categoria.Descripcion;

                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo insertar la categoría";
            }
            catch (Exception ex) {
                throw ex;
            }
            finally
            {
                if (conexion.State != ConnectionState.Closed) {
                    conexion.Close();
                }
            }

            return respuesta;
        }
        public static string Actualizar(Categoria categoria) {
            string respuesta; 
            SqlConnection conexion = new SqlConnection();

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("categoria_actualizar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@idcategoria", SqlDbType.Int).Value = categoria.IdCategoria;
                cmd.Parameters.Add("@nombre", SqlDbType.VarChar, 50).Value = categoria.Nombre;
                cmd.Parameters.Add("@descripcion", SqlDbType.VarChar, 255).Value = categoria.Descripcion;

                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo actualizar la categoría";
            }
            catch (Exception ex) {
                throw ex;
            }
            finally
            {
                if (conexion.State != ConnectionState.Closed) {
                    conexion.Close();
                }
            }

            return respuesta;
        }

        public static string Activar(int id) {
            string respuesta; 
            SqlConnection conexion = new SqlConnection();

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("categoria_activar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@idcategoria", SqlDbType.Int).Value = id;
       
                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo activar la categoría";
            }
            catch (Exception ex) {
                throw ex;
            }
            finally
            {
                if (conexion.State != ConnectionState.Closed) {
                    conexion.Close();
                }
            }

            return respuesta;
        }
        public static string Desactivar(int id) {
            string respuesta; 
            SqlConnection conexion = new SqlConnection();

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("categoria_desactivar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@idcategoria", SqlDbType.Int).Value = id;
       
                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo desactivar la categoría";
            }
            catch (Exception ex) {
                throw ex;
            }
            finally
            {
                if (conexion.State != ConnectionState.Closed) {
                    conexion.Close();
                }
            }

            return respuesta;
        }

        public static string Eliminar(int id) {
            string respuesta; 
            SqlConnection conexion = new SqlConnection();

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("categoria_eliminar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@idcategoria", SqlDbType.Int).Value = id;
       
                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo eliminar la categoría";
            }
            catch (Exception ex) {
                throw ex;
            }
            finally
            {
                if (conexion.State != ConnectionState.Closed) {
                    conexion.Close();
                }
            }

            return respuesta;
        }

        public static bool Existe(string nombreCategoria)
        {
            bool result = false;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("categoria_existe", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@valor", SqlDbType.VarChar).Value = nombreCategoria;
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
    }
}
