using Controller_POS_ISTLC.Clases;
using Model_POS_ISTLC.Clases;
using View_POS_ISTLC;

namespace POS_ISTLC
{
    public partial class frmInicioSesion : Form
    {
        public frmInicioSesion()
        {
            InitializeComponent();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnInicioSesion_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContrasena.Text))
            {
                MessageBox.Show("Debe ingresar un usuario y una contraseña.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Usuario? usuario = new UsuarioController().getLogin(
                    txtUsuario.Text.Trim(), txtContrasena.Text);

                if (usuario == null)
                {
                    MessageBox.Show("Usuario o contraseña incorrectos.", "Inicio de sesión",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                Comunes.UsuarioLogueado = usuario;
                MessageBox.Show($"Bienvenido, {usuario.Nombres_Completos}!", "Inicio de sesión",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                Hide();
                using (View_POS_ISTLC.Menu menuPrincipal = new View_POS_ISTLC.Menu())
                {
                    menuPrincipal.ShowDialog();
                }
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
