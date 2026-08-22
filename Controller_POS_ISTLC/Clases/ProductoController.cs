using Data_POS_ISTLC.Clases;
using Model_POS_ISTLC.Clases;

namespace Controller_POS_ISTLC.Clases
{
    public class ProductoController
    {
        private readonly ProductoData productoData = new ProductoData();

        public void InsertarProducto(string codigo, string nombre, string descripcion,
            decimal precio, int stock)
        {
            ValidarProducto(codigo, nombre, precio, stock);
            productoData.InsertarProductoData(new Producto(codigo.Trim(), nombre.Trim(),
                descripcion.Trim(), precio, stock, "ACTIVO"));
        }

        public List<Producto> ConsultarProductos(string? codigo = null)
        {
            return productoData.ConsultarProductosData(codigo?.Trim());
        }

        public void ActualizarProducto(string codigo, string nombre, string descripcion,
            decimal precio, int stock, string estado)
        {
            ValidarProducto(codigo, nombre, precio, stock);
            productoData.ActualizarProductoData(new Producto(codigo.Trim(), nombre.Trim(),
                descripcion.Trim(), precio, stock, estado));
        }

        public void EliminarProducto(string codigo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("Ingrese el código del producto que desea eliminar.");

            productoData.EliminarProductoData(codigo.Trim());
        }

        private static void ValidarProducto(string codigo, string nombre, decimal precio, int stock)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("El código es obligatorio.");
            if (string.IsNullOrWhiteSpace(nombre))
                throw new ArgumentException("El nombre del producto es obligatorio.");
            if (precio < 0)
                throw new ArgumentException("El precio no puede ser negativo.");
            if (stock < 0)
                throw new ArgumentException("El stock no puede ser negativo.");
        }
    }
}
