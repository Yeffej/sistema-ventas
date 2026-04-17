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
    public class DArticulo
    {
        // Listar todos los artículos
        public static DataTable Listar()
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("articulo_listar", conexion);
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

        // Filtrar articulos en base a un valor.
        public static DataTable Buscar(string valor)
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("articulo_buscar", conexion);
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

        public static DataTable BuscarCodigo(string valor)
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("articulo_buscar_codigo", conexion);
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

        public static DataTable BuscarCodigoVenta(string valor)
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("articulo_buscar_codigo_venta", conexion);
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

        public static DataTable BuscarVenta(string valor)
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("articulo_buscar_venta", conexion);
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

        public static string Insertar(Articulo articulo) 
        {
            string respuesta;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("articulo_insertar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@idcategoria", SqlDbType.Int).Value = articulo.IdCategoria;
                cmd.Parameters.Add("@codigo", SqlDbType.VarChar).Value = articulo.Codigo;
                cmd.Parameters.Add("@nombre", SqlDbType.VarChar).Value = articulo.Nombre;
                cmd.Parameters.Add("@precio_venta", SqlDbType.Decimal).Value = articulo.PrecioVenta;
                cmd.Parameters.Add("@stock", SqlDbType.Int).Value = articulo.Stock;
                cmd.Parameters.Add("@descripcion", SqlDbType.VarChar).Value = articulo.Descripcion;
                cmd.Parameters.Add("@imagen", SqlDbType.VarChar).Value = articulo.Imagen;

                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo insertar el artículo";
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                if(conexion != null && conexion.State != ConnectionState.Closed )
                {
                    conexion.Close();
                }
            }

            return respuesta;
        }
        
        public static string Actualizar(Articulo articulo) 
        {
            string respuesta;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("articulo_actualizar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.Add("@idarticulo", SqlDbType.Int).Value = articulo.IdArticulo;
                cmd.Parameters.Add("@idcategoria", SqlDbType.Int).Value = articulo.IdCategoria;
                cmd.Parameters.Add("@codigo", SqlDbType.VarChar).Value = articulo.Codigo;
                cmd.Parameters.Add("@nombre", SqlDbType.VarChar).Value = articulo.Nombre;
                cmd.Parameters.Add("@precio_venta", SqlDbType.Decimal).Value = articulo.PrecioVenta;
                cmd.Parameters.Add("@stock", SqlDbType.Int).Value = articulo.Stock;
                cmd.Parameters.Add("@descripcion", SqlDbType.VarChar).Value = articulo.Descripcion;
                cmd.Parameters.Add("@imagen", SqlDbType.VarChar).Value = articulo.Imagen;

                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo actualizar el artículo";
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
        
        public static string Activar(int idArticulo) 
        {
            string respuesta;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("articulo_activar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@idarticulo", SqlDbType.Int).Value = idArticulo;

                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo activar el artículo";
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

        public static string Desactivar(int idArticulo) 
        {
            string respuesta;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("articulo_desactivar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@idarticulo", SqlDbType.Int).Value = idArticulo;

                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo desactivar el artículo";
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
        
        public static string Eliminar(int idArticulo) 
        {
            string respuesta;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("articulo_eliminar", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@idarticulo", SqlDbType.Int).Value = idArticulo;

                conexion.Open();
                respuesta = cmd.ExecuteNonQuery() == 1 ? "OK" : "Error: no se pudo eliminar el artículo";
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


        // Lista todas las categorías activas, estas son las categorias que el usuario puede seleccionar.
        public static DataTable ListarCategorias() 
        {
            DataTable dt = new DataTable();
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("categoria_seleccionar", conexion);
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
        
        public static bool Existe(string nombreArticulo) 
        {
            bool result = false;
            SqlConnection conexion = null;

            try
            {
                conexion = Conexion.ObtenerInstancia().CrearConexion();
                SqlCommand cmd = new SqlCommand("articulo_existe", conexion);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.Add("@valor", SqlDbType.VarChar).Value = nombreArticulo;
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
