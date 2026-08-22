namespace View_POS_ISTLC
{
    partial class Menu
    {
        private System.ComponentModel.IContainer? components = null;

        private Label lblCodigo = null!;
        private Label lblNombres = null!;

        private Button btnClientes = null!;
        private Button btnProductos = null!;
        private Button btnFacturas = null!;
        private Button btnSalir = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            Panel pnLateral = new Panel();

            Label lblMarca = new Label();
            Label lblSesion = new Label();
            Label lblAutor = new Label();
            Label lblTitulo = new Label();
            Label lblSubtitulo = new Label();

            lblCodigo = new Label();
            lblNombres = new Label();

            btnClientes = new Button();
            btnProductos = new Button();
            btnFacturas = new Button();
            btnSalir = new Button();

            pnLateral.SuspendLayout();
            SuspendLayout();

            // =====================================================
            // PANEL LATERAL
            // =====================================================

            pnLateral.BackColor = Color.FromArgb(15, 76, 92);

            pnLateral.Controls.Add(lblMarca);
            pnLateral.Controls.Add(lblSesion);
            pnLateral.Controls.Add(lblCodigo);
            pnLateral.Controls.Add(lblNombres);
            pnLateral.Controls.Add(lblAutor);

            pnLateral.Dock = DockStyle.Left;

            // Aumentamos la altura porque ahora tenemos un botón más
            pnLateral.Size = new Size(205, 440);

            // =====================================================
            // MARCA
            // =====================================================

            lblMarca.AutoSize = true;

            lblMarca.Font = new Font(
                "Segoe UI",
                24F,
                FontStyle.Bold);

            lblMarca.ForeColor = Color.White;

            lblMarca.Location = new Point(46, 28);

            lblMarca.Text = "POS";

            // =====================================================
            // SESIÓN
            // =====================================================

            lblSesion.AutoSize = true;

            lblSesion.Font = new Font(
                "Segoe UI",
                9F,
                FontStyle.Bold);

            lblSesion.ForeColor =
                Color.FromArgb(116, 210, 198);

            lblSesion.Location =
                new Point(20, 111);

            lblSesion.Text =
                "SESIÓN ACTIVA";

            // =====================================================
            // CÓDIGO
            // =====================================================

            lblCodigo.AutoSize = true;

            lblCodigo.ForeColor = Color.White;

            lblCodigo.Location =
                new Point(20, 145);

            lblCodigo.Text = "Código";

            // =====================================================
            // NOMBRES
            // =====================================================

            lblNombres.ForeColor = Color.White;

            lblNombres.Location =
                new Point(20, 176);

            lblNombres.Size =
                new Size(165, 55);

            lblNombres.Text = "Nombres";

            // =====================================================
            // AUTOR
            // =====================================================

            lblAutor.AutoSize = true;

            lblAutor.ForeColor =
                Color.FromArgb(191, 232, 226);

            lblAutor.Location =
                new Point(20, 395);

            lblAutor.Text =
                "Mike España";

            // =====================================================
            // TITULO
            // =====================================================

            lblTitulo.AutoSize = true;

            lblTitulo.Font = new Font(
                "Segoe UI Semibold",
                22F,
                FontStyle.Bold);

            lblTitulo.ForeColor =
                Color.FromArgb(15, 76, 92);

            lblTitulo.Location =
                new Point(238, 25);

            lblTitulo.Text =
                "Panel principal";

            // =====================================================
            // SUBTITULO
            // =====================================================

            lblSubtitulo.AutoSize = true;

            lblSubtitulo.ForeColor =
                Color.DimGray;

            lblSubtitulo.Location =
                new Point(243, 75);

            lblSubtitulo.Text =
                "Seleccione el módulo con el que desea trabajar";

            // =====================================================
            // BOTÓN CLIENTES
            // =====================================================

            ConfigurarOpcion(
                btnClientes,
                "CLIENTES",
                243,
                125,
                Color.FromArgb(21, 121, 112),
                btnClientes_Click);

            // =====================================================
            // BOTÓN PRODUCTOS
            // =====================================================

            ConfigurarOpcion(
                btnProductos,
                "PRODUCTOS",
                243,
                195,
                Color.FromArgb(20, 94, 115),
                btnProductos_Click);

            // =====================================================
            // BOTÓN FACTURAS
            // =====================================================

            ConfigurarOpcion(
                btnFacturas,
                "EMITIR FACTURA",
                243,
                265,
                Color.FromArgb(126, 91, 145),
                btnFacturas_Click);

            // =====================================================
            // BOTÓN SALIR
            // =====================================================

            ConfigurarOpcion(
                btnSalir,
                "CERRAR",
                243,
                335,
                Color.FromArgb(92, 104, 108),
                btnSalir_Click);

            // =====================================================
            // CONFIGURACIÓN FORMULARIO
            // =====================================================

            AutoScaleDimensions =
                new SizeF(8F, 20F);

            AutoScaleMode =
                AutoScaleMode.Font;

            BackColor =
                Color.FromArgb(246, 249, 249);

            ClientSize =
                new Size(650, 440);

            Controls.AddRange(
                new Control[]
                {
                    lblTitulo,
                    lblSubtitulo,
                    btnClientes,
                    btnProductos,
                    btnFacturas,
                    btnSalir,
                    pnLateral
                });

            FormBorderStyle =
                FormBorderStyle.FixedSingle;

            MaximizeBox = false;

            Name = "Menu";

            StartPosition =
                FormStartPosition.CenterScreen;

            Text =
                "POS ISTLC | Menú - Mike España";

            Load += Menu_Load;

            pnLateral.ResumeLayout(false);
            pnLateral.PerformLayout();

            ResumeLayout(false);
            PerformLayout();
        }

        private static void ConfigurarOpcion(
            Button boton,
            string texto,
            int x,
            int y,
            Color color,
            EventHandler evento)
        {
            boton.BackColor = color;

            boton.FlatAppearance.BorderSize = 0;

            boton.FlatStyle =
                FlatStyle.Flat;

            boton.Font =
                new Font(
                    "Segoe UI",
                    11F,
                    FontStyle.Bold);

            boton.ForeColor =
                Color.White;

            boton.Location =
                new Point(x, y);

            boton.Size =
                new Size(360, 52);

            boton.Text =
                texto;

            boton.TextAlign =
                ContentAlignment.MiddleLeft;

            boton.Padding =
                new Padding(24, 0, 0, 0);

            boton.UseVisualStyleBackColor =
                false;

            boton.Click += evento;
        }
    }
}