namespace View_POS_ISTLC
{
    partial class frmProducto
    {
        private System.ComponentModel.IContainer? components = null;
        private TextBox txtCodigo = null!;
        private TextBox txtNombre = null!;
        private TextBox txtDescripcion = null!;
        private TextBox txtPrecio = null!;
        private TextBox txtStock = null!;
        private ComboBox cboEstado = null!;
        private Button btnGrabar = null!;
        private Button btnConsultar = null!;
        private Button btnActualizar = null!;
        private Button btnEliminar = null!;
        private Button btnLimpiar = null!;
        private DataGridView dgvProductos = null!;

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
            txtCodigo = new TextBox();
            txtNombre = new TextBox();
            txtDescripcion = new TextBox();
            txtPrecio = new TextBox();
            txtStock = new TextBox();
            cboEstado = new ComboBox();
            btnGrabar = new Button();
            btnConsultar = new Button();
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnLimpiar = new Button();
            dgvProductos = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            pnFormulario.SuspendLayout();
            SuspendLayout();
            pnFormulario.BackColor = Color.FromArgb(20, 94, 115);
            pnFormulario.Controls.Add(lblMarca);
            pnFormulario.Controls.Add(lblAyuda);
            pnFormulario.Controls.Add(CrearEtiqueta("Código", 22, 117));
            pnFormulario.Controls.Add(txtCodigo);
            pnFormulario.Controls.Add(CrearEtiqueta("Nombre", 22, 187));
            pnFormulario.Controls.Add(txtNombre);
            pnFormulario.Controls.Add(CrearEtiqueta("Descripción", 22, 257));
            pnFormulario.Controls.Add(txtDescripcion);
            pnFormulario.Controls.Add(CrearEtiqueta("Precio", 22, 327));
            pnFormulario.Controls.Add(txtPrecio);
            pnFormulario.Controls.Add(CrearEtiqueta("Stock", 22, 397));
            pnFormulario.Controls.Add(txtStock);
            pnFormulario.Controls.Add(CrearEtiqueta("Estado", 22, 467));
            pnFormulario.Controls.Add(cboEstado);
            pnFormulario.Controls.AddRange(new Control[] { btnGrabar, btnConsultar,
                btnActualizar, btnEliminar, btnLimpiar });
            pnFormulario.Dock = DockStyle.Left;
            pnFormulario.Size = new Size(330, 660);
            lblMarca.AutoSize = true;
            lblMarca.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblMarca.ForeColor = Color.White;
            lblMarca.Location = new Point(20, 20);
            lblMarca.Text = "FICHA DE PRODUCTO";
            lblAyuda.AutoSize = true;
            lblAyuda.ForeColor = Color.FromArgb(196, 228, 236);
            lblAyuda.Location = new Point(22, 63);
            lblAyuda.Text = "Datos de inventario y precio";
            ConfigurarCampo(txtCodigo, 22, 141, 284);
            ConfigurarCampo(txtNombre, 22, 211, 284);
            ConfigurarCampo(txtDescripcion, 22, 281, 284);
            ConfigurarCampo(txtPrecio, 22, 351, 284);
            ConfigurarCampo(txtStock, 22, 421, 284);
            cboEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cboEstado.Items.AddRange(new object[] { "ACTIVO", "INACTIVO" });
            cboEstado.Location = new Point(22, 491);
            cboEstado.Size = new Size(284, 28);
            ConfigurarBoton(btnGrabar, "GUARDAR", 22, 550, 135, Color.FromArgb(130, 220, 209), Color.FromArgb(20, 94, 115), btnGrabar_Click);
            ConfigurarBoton(btnConsultar, "BUSCAR", 171, 550, 135, Color.White, Color.FromArgb(20, 94, 115), btnConsultar_Click);
            ConfigurarBoton(btnActualizar, "EDITAR", 22, 600, 88, Color.FromArgb(31, 145, 135), Color.White, btnActualizar_Click);
            ConfigurarBoton(btnEliminar, "BORRAR", 120, 600, 88, Color.FromArgb(191, 76, 76), Color.White, btnEliminar_Click);
            ConfigurarBoton(btnLimpiar, "NUEVO", 218, 600, 88, Color.FromArgb(92, 104, 108), Color.White, btnLimpiar_Click);
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 21F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(20, 94, 115);
            lblTitulo.Location = new Point(362, 23);
            lblTitulo.Text = "Catálogo de productos";
            lblTabla.AutoSize = true;
            lblTabla.ForeColor = Color.DimGray;
            lblTabla.Location = new Point(366, 76);
            lblTabla.Text = "Inventario registrado — seleccione una fila para editar";
            ConfigurarTabla(dgvProductos, 362, 112, 690, 515);
            dgvProductos.Columns.Add(CrearColumna("Código", "Codigo"));
            dgvProductos.Columns.Add(CrearColumna("Nombre", "Nombre"));
            dgvProductos.Columns.Add(CrearColumna("Descripción", "Descripcion"));
            dgvProductos.Columns.Add(CrearColumna("Precio", "Precio"));
            dgvProductos.Columns.Add(CrearColumna("Stock", "Stock"));
            dgvProductos.Columns.Add(CrearColumna("Estado", "Estado"));
            dgvProductos.CellClick += dgvProductos_CellClick;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(246, 249, 249);
            ClientSize = new Size(1080, 660);
            Controls.AddRange(new Control[] { lblTitulo, lblTabla, dgvProductos, pnFormulario });
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "frmProducto";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Productos | Mike España";
            Load += frmProducto_Load;
            pnFormulario.ResumeLayout(false);
            pnFormulario.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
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
            tabla.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(20, 94, 115);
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
