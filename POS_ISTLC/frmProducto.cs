using Controller_POS_ISTLC.Clases;
using Model_POS_ISTLC.Clases;

namespace View_POS_ISTLC
{
    public partial class frmProducto : Form
    {
        private readonly ProductoController productoController = new ProductoController();

        public frmProducto()
        {
            InitializeComponent();
            cboEstado.SelectedIndex = 0;
        }

        private void frmProducto_Load(object sender, EventArgs e)
        {
            ConsultarProductos();
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            EjecutarOperacion(() =>
            {
                productoController.InsertarProducto(txtCodigo.Text, txtNombre.Text,
                    txtDescripcion.Text, ObtenerPrecio(), ObtenerStock());
                MessageBox.Show("Producto grabado correctamente.", "Productos",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                ConsultarProductos();
            });
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            ConsultarProductos(string.IsNullOrWhiteSpace(txtCodigo.Text) ? null : txtCodigo.Text);
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            EjecutarOperacion(() =>
            {
                productoController.ActualizarProducto(txtCodigo.Text, txtNombre.Text,
                    txtDescripcion.Text, ObtenerPrecio(), ObtenerStock(), cboEstado.Text);
                MessageBox.Show("Producto actualizado correctamente.", "Productos",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                ConsultarProductos();
            });
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCodigo.Text))
            {
                MessageBox.Show("Seleccione o consulte el producto que desea eliminar.", "Productos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"¿Desea eliminar el producto {txtCodigo.Text}?",
                "Confirmar eliminación", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;

            EjecutarOperacion(() =>
            {
                productoController.EliminarProducto(txtCodigo.Text);
                MessageBox.Show("Producto eliminado correctamente.", "Productos",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                ConsultarProductos();
            });
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            ConsultarProductos();
        }

        private void dgvProductos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvProductos.Rows[e.RowIndex].DataBoundItem is not Producto producto)
                return;

            txtCodigo.Text = producto.Codigo;
            txtNombre.Text = producto.Nombre;
            txtDescripcion.Text = producto.Descripcion;
            txtPrecio.Text = producto.Precio.ToString("0.00");
            txtStock.Text = producto.Stock.ToString();
            cboEstado.Text = producto.Estado;
            txtCodigo.ReadOnly = true;
        }

        private void ConsultarProductos(string? codigo = null)
        {
            EjecutarOperacion(() =>
            {
                dgvProductos.DataSource = null;
                dgvProductos.DataSource = productoController.ConsultarProductos(codigo);
            });
        }

        private decimal ObtenerPrecio()
        {
            if (!decimal.TryParse(txtPrecio.Text, out decimal precio))
                throw new ArgumentException("Ingrese un precio válido.");
            return precio;
        }

        private int ObtenerStock()
        {
            if (!int.TryParse(txtStock.Text, out int stock))
                throw new ArgumentException("Ingrese un stock válido, sin decimales.");
            return stock;
        }

        private void LimpiarFormulario()
        {
            txtCodigo.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            txtPrecio.Clear();
            txtStock.Clear();
            cboEstado.SelectedIndex = 0;
            txtCodigo.ReadOnly = false;
            txtCodigo.Focus();
        }

        private static void EjecutarOperacion(Action operacion)
        {
            try
            {
                operacion();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
