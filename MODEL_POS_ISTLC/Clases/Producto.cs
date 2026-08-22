namespace Model_POS_ISTLC.Clases
{
    public class Producto
    {
        public Producto(string codigo, string nombre, string descripcion,
            decimal precio, int stock, string estado)
        {
            Codigo = codigo;
            Nombre = nombre;
            Descripcion = descripcion;
            Precio = precio;
            Stock = stock;
            Estado = estado;
        }

        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Descripcion { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }
        public string Estado { get; set; }
    }
}
