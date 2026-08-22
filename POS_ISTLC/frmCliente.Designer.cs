namespace View_POS_ISTLC
{
    partial class frmCliente
    {
        private System.ComponentModel.IContainer? components = null;
        private TextBox txtCedula = null!;
        private TextBox txtNombres = null!;
        private TextBox txtApellidos = null!;
        private TextBox txtMail = null!;
        private TextBox txtDireccion = null!;
        private TextBox txtCelular = null!;
        private ComboBox cboEstado = null!;
        private Button btnGrabar = null!;
        private Button btnConsultar = null!;
        private Button btnActualizar = null!;
        private Button btnEliminar = null!;
        private Button btnLimpiar = null!;
        private DataGridView dgvClientes = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Panel pnFormulario = new Panel();
            Label lblMarca = new Label();
            Label lblAyuda = new Label();
            Label lblTitulo = new Label();
            Label lblTabla = new Label();
            txtCedula = new TextBox();
            txtNombres = new TextBox();
            txtApellidos = new TextBox();
            txtMail = new TextBox();
            txtDireccion = new TextBox();
            txtCelular = new TextBox();
            cboEstado = new ComboBox();
            btnGrabar = new Button();
            btnConsultar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            dgvClientes = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            pnFormulario.SuspendLayout();
            SuspendLayout();
            pnFormulario.BackColor = Color.FromArgb(15, 76, 92);
            pnFormulario.Controls.Add(lblMarca);
            pnFormulario.Controls.Add(lblAyuda);
            pnFormulario.Controls.Add(CrearEtiqueta("Cédula", 22, 105));
            pnFormulario.Controls.Add(txtCedula);
            pnFormulario.Controls.Add(CrearEtiqueta("Nombres", 22, 168));
            pnFormulario.Controls.Add(txtNombres);
            pnFormulario.Controls.Add(CrearEtiqueta("Apellidos", 22, 231));
            pnFormulario.Controls.Add(txtApellidos);
            pnFormulario.Controls.Add(CrearEtiqueta("Correo", 22, 294));
            pnFormulario.Controls.Add(txtMail);
            pnFormulario.Controls.Add(CrearEtiqueta("Dirección", 22, 357));
            pnFormulario.Controls.Add(txtDireccion);
            pnFormulario.Controls.Add(CrearEtiqueta("Celular", 22, 420));
            pnFormulario.Controls.Add(txtCelular);
            pnFormulario.Controls.Add(CrearEtiqueta("Estado", 22, 483));
            pnFormulario.Controls.Add(cboEstado);
            pnFormulario.Controls.AddRange(new Control[] { btnGrabar, btnConsultar,
                btnActualizar, btnEliminar, btnLimpiar });
            pnFormulario.Dock = DockStyle.Left;
            pnFormulario.Size = new Size(330, 660);
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblMarca.ForeColor = Color.White;
            lblMarca.Location = new Point(20, 18);
            lblMarca.Text = "FICHA DE CLIENTE";
            lblAyuda.AutoSize = true;
            lblAyuda.ForeColor = Color.FromArgb(191, 232, 226);
            lblAyuda.Location = new Point(22, 61);
            lblAyuda.Text = "Complete o seleccione un registro";
            ConfigurarCampo(txtCedula, 22, 129, 284);
            ConfigurarCampo(txtNombres, 22, 192, 284);
            ConfigurarCampo(txtApellidos, 22, 255, 284);
            ConfigurarCampo(txtMail, 22, 318, 284);
            ConfigurarCampo(txtDireccion, 22, 381, 284);
            ConfigurarCampo(txtCelular, 22, 444, 284);
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.Items.AddRange(new object[] { "ACTIVO", "INACTIVO" });
            cboEstado.Location = new Point(22, 507);
            cboEstado.Size = new Size(284, 28);
            ConfigurarBoton(btnGrabar, "GUARDAR", 22, 558, 135, Color.FromArgb(116, 210, 198), Color.FromArgb(15, 76, 92), btnGrabar_Click);
            ConfigurarBoton(btnConsultar, "BUSCAR", 171, 558, 135, Color.White, Color.FromArgb(15, 76, 92), btnConsultar_Click);
            ConfigurarBoton(btnActualizar, "EDITAR", 22, 608, 88, Color.FromArgb(31, 145, 135), Color.White, btnActualizar_Click);
            ConfigurarBoton(btnEliminar, "BORRAR", 120, 608, 88, Color.FromArgb(191, 76, 76), Color.White, btnEliminar_Click);
            ConfigurarBoton(btnLimpiar, "NUEVO", 218, 608, 88, Color.FromArgb(92, 104, 108), Color.White, btnLimpiar_Click);
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(15, 76, 92);
            lblTitulo.Location = new Point(362, 23);
            lblTitulo.Text = "Administración de clientes";
            lblTabla.AutoSize = true;
            lblTabla.ForeColor = Color.DimGray;
            lblTabla.Location = new Point(366, 76);
            lblTabla.Text = "Listado general — seleccione una fila para editar";
            ConfigurarTabla(dgvClientes, 362, 112, 690, 515);
            dgvClientes.Columns.Add(CrearColumna("Cédula", "Cedula"));
            dgvClientes.Columns.Add(CrearColumna("Nombres", "Nombres"));
            dgvClientes.Columns.Add(CrearColumna("Apellidos", "Apellidos"));
            dgvClientes.Columns.Add(CrearColumna("Correo", "Mail"));
            dgvClientes.Columns.Add(CrearColumna("Dirección", "Direccion"));
            dgvClientes.Columns.Add(CrearColumna("Celular", "Celular"));
            dgvClientes.Columns.Add(CrearColumna("Estado", "Estado"));
            dgvClientes.CellClick += dgvClientes_CellClick;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 249, 249);
            ClientSize = new Size(1080, 660);
            Controls.AddRange(new Control[] { lblTitulo, lblTabla, dgvClientes, pnFormulario });
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmCliente";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Clientes | Mike España";
            Load += frmCliente_Load;
            pnFormulario.ResumeLayout(false);
            pnFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private static Label CrearEtiqueta(string texto, int x, int y) => new Label
        {
            AutoSize = true, ForeColor = Color.White, Location = new Point(x, y), Text = texto
        };

        private static void ConfigurarCampo(TextBox campo, int x, int y, int ancho)
        {
            campo.BorderStyle = BorderStyle.FixedSingle;
            campo.Location = new Point(x, y);
            campo.Size = new Size(ancho, 27);
        }

        private static void ConfigurarBoton(Button boton, string texto, int x, int y, int ancho,
            Color fondo, Color textoColor, EventHandler evento)
        {
            boton.BackColor = fondo;
            boton.FlatAppearance.BorderSize = 0;
            boton.FlatStyle = FlatStyle.Flat;
            boton.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            boton.ForeColor = textoColor;
            boton.Location = new Point(x, y);
            boton.Size = new Size(ancho, 38);
            boton.Text = texto;
            boton.UseVisualStyleBackColor = false;
            boton.Click += evento;
        }

        private static void ConfigurarTabla(DataGridView tabla, int x, int y, int ancho, int alto)
        {
            tabla.AllowUserToAddRows = false;
            tabla.AllowUserToDeleteRows = false;
            tabla.AutoGenerateColumns = false;
            tabla.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            tabla.BackgroundColor = Color.White;
            tabla.BorderStyle = BorderStyle.None;
            tabla.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(21, 121, 112);
            tabla.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            tabla.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tabla.ColumnHeadersHeight = 38;
            tabla.EnableHeadersVisualStyles = false;
            tabla.Location = new Point(x, y);
            tabla.MultiSelect = false;
            tabla.ReadOnly = true;
            tabla.RowHeadersVisible = false;
            tabla.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            tabla.Size = new Size(ancho, alto);
        }

        private static DataGridViewTextBoxColumn CrearColumna(string titulo, string propiedad) => new()
        {
            HeaderText = titulo, DataPropertyName = propiedad, Name = "col" + propiedad
        };
    }
}
