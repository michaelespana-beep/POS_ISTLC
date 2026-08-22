namespace POS_ISTLC
{
    partial class frmInicioSesion
    {
        private System.ComponentModel.IContainer? components = null;
        private TextBox txtUsuario = null!;
        private TextBox txtContrasena = null!;
        private Button btnInicioSesion = null!;
        private Button btnSalir = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Panel pnMarca = new Panel();
            Label lblPos = new Label();
            Label lblAutor = new Label();
            Label lblBienvenida = new Label();
            Label lblUsuario = new Label();
            Label lblContrasena = new Label();
            txtUsuario = new TextBox();
            txtContrasena = new TextBox();
            btnInicioSesion = new Button();
            btnSalir = new Button();
            pnMarca.SuspendLayout();
            SuspendLayout();
            pnMarca.BackColor = Color.FromArgb(15, 76, 92);
            pnMarca.Controls.Add(lblPos);
            pnMarca.Controls.Add(lblAutor);
            pnMarca.Dock = DockStyle.Left;
            pnMarca.Size = new Size(195, 315);
            lblPos.AutoSize = true;
            lblPos.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblPos.ForeColor = Color.White;
            lblPos.Location = new Point(50, 72);
            lblPos.Text = "POS";
            lblAutor.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            lblAutor.ForeColor = Color.FromArgb(191, 232, 226);
            lblAutor.Location = new Point(18, 160);
            lblAutor.Size = new Size(160, 54);
            lblAutor.Text = "Sistema de ventas\nMike España";
            lblAutor.TextAlign = ContentAlignment.MiddleCenter;
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold);
            lblBienvenida.ForeColor = Color.FromArgb(15, 76, 92);
            lblBienvenida.Location = new Point(229, 27);
            lblBienvenida.Text = "Iniciar sesión";
            lblUsuario.AutoSize = true;
            lblUsuario.Location = new Point(231, 87);
            lblUsuario.Text = "Usuario";
            txtUsuario.BorderStyle = BorderStyle.FixedSingle;
            txtUsuario.Location = new Point(231, 111);
            txtUsuario.Size = new Size(250, 27);
            lblContrasena.AutoSize = true;
            lblContrasena.Location = new Point(231, 151);
            lblContrasena.Text = "Contraseña";
            txtContrasena.BorderStyle = BorderStyle.FixedSingle;
            txtContrasena.Location = new Point(231, 175);
            txtContrasena.Size = new Size(250, 27);
            txtContrasena.UseSystemPasswordChar = true;
            btnInicioSesion.BackColor = Color.FromArgb(21, 121, 112);
            btnInicioSesion.FlatAppearance.BorderSize = 0;
            btnInicioSesion.FlatStyle = FlatStyle.Flat;
            btnInicioSesion.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnInicioSesion.ForeColor = Color.White;
            btnInicioSesion.Location = new Point(231, 230);
            btnInicioSesion.Size = new Size(155, 42);
            btnInicioSesion.Text = "INGRESAR";
            btnInicioSesion.UseVisualStyleBackColor = false;
            btnInicioSesion.Click += btnInicioSesion_Click;
            btnSalir.BackColor = Color.FromArgb(224, 230, 231);
            btnSalir.FlatAppearance.BorderSize = 0;
            btnSalir.FlatStyle = FlatStyle.Flat;
            btnSalir.Location = new Point(395, 230);
            btnSalir.Size = new Size(86, 42);
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = false;
            btnSalir.Click += btnSalir_Click;
            AcceptButton = btnInicioSesion;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(520, 315);
            Controls.AddRange(new Control[] { lblBienvenida, lblUsuario, txtUsuario,
                lblContrasena, txtContrasena, btnInicioSesion, btnSalir, pnMarca });
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmInicioSesion";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "POS ISTLC | Acceso - Mike España";
            pnMarca.ResumeLayout(false);
            pnMarca.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
