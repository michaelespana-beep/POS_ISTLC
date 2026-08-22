using Controller_POS_ISTLC.Clases;
using Model_POS_ISTLC.Clases;

namespace View_POS_ISTLC
{
    public partial class frmCliente : Form
    {
        private readonly ClienteController clienteController = new ClienteController();

        public frmCliente()
        {
            InitializeComponent();
            cboEstado.SelectedIndex = 0;
        }

        private void frmCliente_Load(object sender, EventArgs e)
        {
            ConsultarClientes();
        }

        private void btnGrabar_Click(object sender, EventArgs e)
        {
            EjecutarOperacion(() =>
            {
                clienteController.InsertarCliente(txtCedula.Text, txtNombres.Text,
                    txtApellidos.Text, txtMail.Text, txtDireccion.Text, txtCelular.Text);
                MessageBox.Show("Cliente grabado correctamente.", "Clientes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                ConsultarClientes();
            });
        }

        private void btnConsultar_Click(object sender, EventArgs e)
        {
            ConsultarClientes(string.IsNullOrWhiteSpace(txtCedula.Text) ? null : txtCedula.Text);
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            EjecutarOperacion(() =>
            {
                clienteController.ActualizarCliente(txtCedula.Text, txtNombres.Text,
                    txtApellidos.Text, txtMail.Text, txtDireccion.Text, txtCelular.Text,
                    cboEstado.Text);
                MessageBox.Show("Cliente actualizado correctamente.", "Clientes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                ConsultarClientes();
            });
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCedula.Text))
            {
                MessageBox.Show("Seleccione o consulte el cliente que desea eliminar.", "Clientes",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"¿Desea eliminar al cliente {txtCedula.Text}?",
                "Confirmar eliminación", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes) return;

            EjecutarOperacion(() =>
            {
                clienteController.EliminarCliente(txtCedula.Text);
                MessageBox.Show("Cliente eliminado correctamente.", "Clientes",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarFormulario();
                ConsultarClientes();
            });
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            LimpiarFormulario();
            ConsultarClientes();
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvClientes.Rows[e.RowIndex].DataBoundItem is not Cliente cliente)
                return;

            txtCedula.Text = cliente.Cedula;
            txtNombres.Text = cliente.Nombres;
            txtApellidos.Text = cliente.Apellidos;
            txtMail.Text = cliente.Mail;
            txtDireccion.Text = cliente.Direccion;
            txtCelular.Text = cliente.Celular;
            cboEstado.Text = cliente.Estado;
            txtCedula.ReadOnly = true;
        }

        private void ConsultarClientes(string? cedula = null)
        {
            EjecutarOperacion(() =>
            {
                dgvClientes.DataSource = null;
                dgvClientes.DataSource = clienteController.ConsultarClientes(cedula);
            });
        }

        private void LimpiarFormulario()
        {
            txtCedula.Clear();
            txtNombres.Clear();
            txtApellidos.Clear();
            txtMail.Clear();
            txtDireccion.Clear();
            txtCelular.Clear();
            cboEstado.SelectedIndex = 0;
            txtCedula.ReadOnly = false;
            txtCedula.Focus();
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
