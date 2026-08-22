using Microsoft.Data.SqlClient;
using Model_POS_ISTLC.Clases;
using System.Data;

namespace Data_POS_ISTLC.Clases
{
    public class ProductoData
    {
        public void InsertarProductoData(Producto producto)
        {
            using SqlConnection conexion = ConexionBD.getConexion();
            using SqlCommand comando = CrearComando(conexion, "SP_INS_PRODUCTO");
            AgregarParametros(comando, producto, incluirEstado: false);
            comando.ExecuteNonQuery();
        }

        public List<Producto> ConsultarProductosData(string? codigo = null)
        {
            List<Producto> productos = new List<Producto>();
            using SqlConnection conexion = ConexionBD.getConexion();
            using SqlCommand comando = CrearComando(conexion, "SP_CONS_PRODUCTOS");
            comando.Parameters.AddWithValue("@CODIGO",
                string.IsNullOrWhiteSpace(codigo) ? DBNull.Value : codigo);

            using SqlDataReader lector = comando.ExecuteReader();
            while (lector.Read())
            {
                productos.Add(new Producto(
                    Convert.ToString(lector["codigo"]) ?? string.Empty,
                    Convert.ToString(lector["nombre"]) ?? string.Empty,
                    Convert.ToString(lector["descripcion"]) ?? string.Empty,
                    Convert.ToDecimal(lector["precio"]),
                    Convert.ToInt32(lector["stock"]),
                    Convert.ToString(lector["estado"]) ?? "ACTIVO"));
            }
            return productos;
        }

        public void ActualizarProductoData(Producto producto)
        {
            using SqlConnection conexion = ConexionBD.getConexion();
            using SqlCommand comando = CrearComando(conexion, "SP_ACT_PRODUCTO");
            AgregarParametros(comando, producto, incluirEstado: true);
            comando.ExecuteNonQuery();
        }

        public void EliminarProductoData(string codigo)
        {
            using SqlConnection conexion = ConexionBD.getConexion();
            using SqlCommand comando = CrearComando(conexion, "SP_ELI_PRODUCTO");
            comando.Parameters.AddWithValue("@CODIGO", codigo);
            comando.ExecuteNonQuery();
        }

        private static void AgregarParametros(SqlCommand comando, Producto producto, bool incluirEstado)
        {
            comando.Parameters.AddWithValue("@CODIGO", producto.Codigo);
            comando.Parameters.AddWithValue("@NOMBRE", producto.Nombre);
            comando.Parameters.AddWithValue("@DESCRIPCION", producto.Descripcion);
            comando.Parameters.AddWithValue("@PRECIO", producto.Precio);
            comando.Parameters.AddWithValue("@STOCK", producto.Stock);
            if (incluirEstado)
                comando.Parameters.AddWithValue("@ESTADO", producto.Estado);
        }

        private static SqlCommand CrearComando(SqlConnection conexion, string procedimiento)
        {
            return new SqlCommand(procedimiento, conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
        }
    }
}
