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
    public class NCategoria
    {
        public static DataTable Listar()
        {
            return DCategoria.Listar();
        }

        public static DataTable Buscar(string valor)
        {
            return DCategoria.Buscar(valor);
        }

        public static string Insertar(Categoria categoria)
        {
            if (categoria.Nombre.Length < 1)
            {
                throw new ArgumentException("El nombre de la categoría no puede estar vacío");
            }

            if (DCategoria.Existe(categoria.Nombre))
            {
                throw new ArgumentException("La categoría que desea insertar ya existe");
            }

            return DCategoria.Insertar(categoria);
        }

        public static string Actualizar(Categoria categoria)
        {
            if (categoria.Nombre.Length < 1)
            {
                throw new ArgumentException("El nombre de la categoría no puede estar vacío");
            }

            if (DCategoria.Existe(categoria.Nombre))
            {
                throw new ArgumentException($"Ya existe una categoría con este nombre: {categoria.Nombre}");
            }

            return DCategoria.Actualizar(categoria);
        }

        public static string Activar(int id)
        {
            return DCategoria.Activar(id);
        }
        public static string Desactivar(int id)
        {
            return DCategoria.Desactivar(id);
        }
        public static string Eliminar(int id)
        {
            return DCategoria.Eliminar(id);
        }
    }
}
