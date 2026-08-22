namespace View_POS_ISTLC
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void Menu_Load(object sender, EventArgs e)
        {
            lblCodigo.Text = Comunes.UsuarioLogueado?.Codigo ?? "Sin usuario";
            lblNombres.Text = Comunes.UsuarioLogueado?.Nombres_Completos
                ?? string.Empty;
        }

        private void btnClientes_Click(object sender, EventArgs e)
        {
            using frmCliente formulario = new frmCliente();
            formulario.ShowDialog();
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            using frmProducto formulario = new frmProducto();
            formulario.ShowDialog();
        }

        private void btnFacturas_Click(object sender, EventArgs e)
        {
            using frmfacturas formulario = new frmfacturas();
            formulario.ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}