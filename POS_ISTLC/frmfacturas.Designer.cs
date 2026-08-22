namespace View_POS_ISTLC
{
    partial class frmfacturas
    {
        private System.ComponentModel.IContainer? components = null;

        // =========================================================
        // CONTROLES
        // =========================================================

        private Panel pnlLateral;
        private Panel pnlPrincipal;
        private Panel pnlCliente;
        private Panel pnlProducto;
        private Panel pnlTotales;

        private Label lblMarca;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblDatosFactura;
        private Label lblFecha;
        private Label lblFechaValor;
        private Label lblClienteTitulo;
        private Label lblCliente;
        private Label lblCedula;
        private Label lblNombreCliente;

        private ComboBox cboCliente;
        private TextBox txtNombreCliente;

        private Label lblProductoTitulo;
        private Label lblCodigoProducto;
        private Label lblNombreProducto;
        private Label lblPrecioProducto;
        private Label lblStockProducto;
        private Label lblCantidad;

        private TextBox txtCodigoProducto;
        private TextBox txtNombreProducto;
        private TextBox txtPrecio;
        private TextBox txtStock;

        private NumericUpDown nudCantidad;

        private Button btnBuscarProducto;
        private Button btnAgregar;
        private Button btnQuitar;
        private Button btnNueva;
        private Button btnGuardar;
        private Button btnCancelar;

        // NUEVOS BOTONES
        private Button btnVistaPrevia;
        private Button btnImprimir;
        private Button btnPDF;

        private DataGridView dgvDetalle;

        private Label lblSubtotal;
        private Label lblIva;
        private Label lblTotal;

        // =========================================================
        // DISPOSE
        // =========================================================

        protected override void Dispose(
            bool disposing)
        {
            if (disposing &&
                components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        // =========================================================
        // INITIALIZE COMPONENT
        // =========================================================

        private void InitializeComponent()
        {
            pnlLateral = new Panel();
            pnlPrincipal = new Panel();
            pnlCliente = new Panel();
            pnlProducto = new Panel();
            pnlTotales = new Panel();

            lblMarca = new Label();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblDatosFactura = new Label();
            lblFecha = new Label();
            lblFechaValor = new Label();

            lblClienteTitulo = new Label();
            lblCliente = new Label();
            lblCedula = new Label();
            lblNombreCliente = new Label();

            cboCliente = new ComboBox();
            txtNombreCliente = new TextBox();

            lblProductoTitulo = new Label();
            lblCodigoProducto = new Label();
            lblNombreProducto = new Label();
            lblPrecioProducto = new Label();
            lblStockProducto = new Label();
            lblCantidad = new Label();

            txtCodigoProducto = new TextBox();
            txtNombreProducto = new TextBox();
            txtPrecio = new TextBox();
            txtStock = new TextBox();

            nudCantidad = new NumericUpDown();

            btnBuscarProducto = new Button();
            btnAgregar = new Button();
            btnQuitar = new Button();
            btnNueva = new Button();
            btnGuardar = new Button();
            btnCancelar = new Button();

            // NUEVOS BOTONES
            btnVistaPrevia = new Button();
            btnImprimir = new Button();
            btnPDF = new Button();

            dgvDetalle = new DataGridView();

            lblSubtotal = new Label();
            lblIva = new Label();
            lblTotal = new Label();

            SuspendLayout();

            // =====================================================
            // FORMULARIO
            // =====================================================

            Text = "POS ISTLC | Emisión de Factura";

            StartPosition =
                FormStartPosition.CenterScreen;

            FormBorderStyle =
                FormBorderStyle.FixedSingle;

            MaximizeBox = false;

            BackColor =
                System.Drawing.Color.FromArgb(
                    246,
                    249,
                    249);

            ClientSize =
                new Size(
                    1180,
                    720);

            // =====================================================
            // PANEL LATERAL
            // =====================================================

            pnlLateral.BackColor =
                System.Drawing.Color.FromArgb(
                    15,
                    76,
                    92);

            pnlLateral.Dock =
                DockStyle.Left;

            pnlLateral.Size =
                new Size(
                    205,
                    720);

            // =====================================================
            // MARCA
            // =====================================================

            lblMarca.AutoSize = true;

            lblMarca.Font =
                new Font(
                    "Segoe UI",
                    25F,
                    FontStyle.Bold);

            lblMarca.ForeColor =
                System.Drawing.Color.White;

            lblMarca.Location =
                new Point(
                    45,
                    35);

            lblMarca.Text =
                "POS";

            // =====================================================
            // INFORMACIÓN LATERAL
            // =====================================================

            Label lblTipoSistema =
                new Label();

            lblTipoSistema.AutoSize = true;

            lblTipoSistema.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            lblTipoSistema.ForeColor =
                System.Drawing.Color.FromArgb(
                    116,
                    210,
                    198);

            lblTipoSistema.Location =
                new Point(
                    20,
                    105);

            lblTipoSistema.Text =
                "MÓDULO DE FACTURACIÓN";

            Label lblInfo =
                new Label();

            lblInfo.AutoSize = false;

            lblInfo.Font =
                new Font(
                    "Segoe UI",
                    9F);

            lblInfo.ForeColor =
                System.Drawing.Color.White;

            lblInfo.Location =
                new Point(
                    20,
                    150);

            lblInfo.Size =
                new Size(
                    165,
                    150);

            lblInfo.Text =
                "Emisión de facturas\n\n" +
                "Seleccione un cliente,\n" +
                "busque sus productos\n" +
                "por código y agregue\n" +
                "los artículos a la factura.";

            Label lblAutor =
                new Label();

            lblAutor.AutoSize = true;

            lblAutor.ForeColor =
                System.Drawing.Color.FromArgb(
                    191,
                    232,
                    226);

            lblAutor.Location =
                new Point(
                    20,
                    670);

            lblAutor.Text =
                "Mike España";

            pnlLateral.Controls.Add(
                lblMarca);

            pnlLateral.Controls.Add(
                lblTipoSistema);

            pnlLateral.Controls.Add(
                lblInfo);

            pnlLateral.Controls.Add(
                lblAutor);

            // =====================================================
            // PANEL PRINCIPAL
            // =====================================================

            pnlPrincipal.Dock =
                DockStyle.Fill;

            pnlPrincipal.BackColor =
                System.Drawing.Color.FromArgb(
                    246,
                    249,
                    249);

            pnlPrincipal.Padding =
                new Padding(25);

            // =====================================================
            // TITULO
            // =====================================================

            lblTitulo.AutoSize = true;

            lblTitulo.Font =
                new Font(
                    "Segoe UI Semibold",
                    22F,
                    FontStyle.Bold);

            lblTitulo.ForeColor =
                System.Drawing.Color.FromArgb(
                    15,
                    76,
                    92);

            lblTitulo.Location =
                new Point(
                    25,
                    20);

            lblTitulo.Text =
                "Emitir factura";

            // =====================================================
            // SUBTITULO
            // =====================================================

            lblSubtitulo.AutoSize = true;

            lblSubtitulo.ForeColor =
                System.Drawing.Color.DimGray;

            lblSubtitulo.Location =
                new Point(
                    29,
                    62);

            lblSubtitulo.Text =
                "Complete los datos y agregue los productos";

            // =====================================================
            // FECHA
            // =====================================================

            lblFecha.AutoSize = true;

            lblFecha.Font =
                new Font(
                    "Segoe UI",
                    9F,
                    FontStyle.Bold);

            lblFecha.ForeColor =
                System.Drawing.Color.FromArgb(
                    15,
                    76,
                    92);

            lblFecha.Location =
                new Point(
                    720,
                    28);

            lblFecha.Text =
                "FECHA";

            lblFechaValor.AutoSize = true;

            lblFechaValor.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            lblFechaValor.ForeColor =
                System.Drawing.Color.DimGray;

            lblFechaValor.Location =
                new Point(
                    720,
                    50);

            lblFechaValor.Text =
                DateTime.Now.ToString(
                    "dd/MM/yyyy");

            // =====================================================
            // PANEL CLIENTE
            // =====================================================

            pnlCliente.BackColor =
                System.Drawing.Color.White;

            pnlCliente.BorderStyle =
                BorderStyle.FixedSingle;

            pnlCliente.Location =
                new Point(
                    25,
                    95);

            pnlCliente.Size =
                new Size(
                    920,
                    125);

            lblClienteTitulo.AutoSize = true;

            lblClienteTitulo.Font =
                new Font(
                    "Segoe UI",
                    11F,
                    FontStyle.Bold);

            lblClienteTitulo.ForeColor =
                System.Drawing.Color.FromArgb(
                    15,
                    76,
                    92);

            lblClienteTitulo.Location =
                new Point(
                    15,
                    12);

            lblClienteTitulo.Text =
                "DATOS DEL CLIENTE";

            lblCliente.AutoSize = true;

            lblCliente.Location =
                new Point(
                    15,
                    50);

            lblCliente.Text =
                "Cliente:";

            cboCliente.DropDownStyle =
                ComboBoxStyle.DropDownList;

            cboCliente.Location =
                new Point(
                    75,
                    47);

            cboCliente.Size =
                new Size(
                    300,
                    28);

            lblNombreCliente.AutoSize = true;

            lblNombreCliente.Location =
                new Point(
                    400,
                    50);

            lblNombreCliente.Text =
                "Nombre:";

            txtNombreCliente.Location =
                new Point(
                    465,
                    47);

            txtNombreCliente.Size =
                new Size(
                    410,
                    27);

            txtNombreCliente.ReadOnly = true;

            lblCedula.AutoSize = true;

            lblCedula.Location =
                new Point(
                    15,
                    87);

            lblCedula.Text =
                "Cédula:";

            pnlCliente.Controls.Add(
                lblClienteTitulo);

            pnlCliente.Controls.Add(
                lblCliente);

            pnlCliente.Controls.Add(
                cboCliente);

            pnlCliente.Controls.Add(
                lblNombreCliente);

            pnlCliente.Controls.Add(
                txtNombreCliente);

            pnlCliente.Controls.Add(
                lblCedula);

            // =====================================================
            // PANEL PRODUCTO
            // =====================================================

            pnlProducto.BackColor =
                System.Drawing.Color.White;

            pnlProducto.BorderStyle =
                BorderStyle.FixedSingle;

            pnlProducto.Location =
                new Point(
                    25,
                    235);

            pnlProducto.Size =
                new Size(
                    920,
                    150);

            lblProductoTitulo.AutoSize = true;

            lblProductoTitulo.Font =
                new Font(
                    "Segoe UI",
                    11F,
                    FontStyle.Bold);

            lblProductoTitulo.ForeColor =
                System.Drawing.Color.FromArgb(
                    15,
                    76,
                    92);

            lblProductoTitulo.Location =
                new Point(
                    15,
                    12);

            lblProductoTitulo.Text =
                "AGREGAR PRODUCTO";

            lblCodigoProducto.AutoSize = true;

            lblCodigoProducto.Location =
                new Point(
                    15,
                    50);

            lblCodigoProducto.Text =
                "Código:";

            txtCodigoProducto.Location =
                new Point(
                    75,
                    47);

            txtCodigoProducto.Size =
                new Size(
                    150,
                    27);

            btnBuscarProducto.Text =
                "BUSCAR";

            btnBuscarProducto.BackColor =
                System.Drawing.Color.FromArgb(
                    20,
                    94,
                    115);

            btnBuscarProducto.ForeColor =
                System.Drawing.Color.White;

            btnBuscarProducto.FlatStyle =
                FlatStyle.Flat;

            btnBuscarProducto.FlatAppearance.BorderSize =
                0;

            btnBuscarProducto.Location =
                new Point(
                    235,
                    45);

            btnBuscarProducto.Size =
                new Size(
                    90,
                    32);

            lblNombreProducto.AutoSize = true;

            lblNombreProducto.Location =
                new Point(
                    345,
                    50);

            lblNombreProducto.Text =
                "Producto:";

            txtNombreProducto.Location =
                new Point(
                    420,
                    47);

            txtNombreProducto.Size =
                new Size(
                    240,
                    27);

            txtNombreProducto.ReadOnly = true;

            lblPrecioProducto.AutoSize = true;

            lblPrecioProducto.Location =
                new Point(
                    680,
                    50);

            lblPrecioProducto.Text =
                "Precio:";

            txtPrecio.Location =
                new Point(
                    730,
                    47);

            txtPrecio.Size =
                new Size(
                    80,
                    27);

            txtPrecio.ReadOnly = true;

            lblStockProducto.AutoSize = true;

            lblStockProducto.Location =
                new Point(
                    15,
                    95);

            lblStockProducto.Text =
                "Stock disponible:";

            txtStock.Location =
                new Point(
                    125,
                    92);

            txtStock.Size =
                new Size(
                    100,
                    27);

            txtStock.ReadOnly = true;

            lblCantidad.AutoSize = true;

            lblCantidad.Location =
                new Point(
                    260,
                    95);

            lblCantidad.Text =
                "Cantidad:";

            nudCantidad.Location =
                new Point(
                    325,
                    92);

            nudCantidad.Size =
                new Size(
                    80,
                    27);

            nudCantidad.Minimum = 1;

            nudCantidad.Maximum = 1000;

            nudCantidad.Value = 1;

            btnAgregar.Text =
                "AGREGAR PRODUCTO";

            btnAgregar.BackColor =
                System.Drawing.Color.FromArgb(
                    21,
                    121,
                    112);

            btnAgregar.ForeColor =
                System.Drawing.Color.White;

            btnAgregar.FlatStyle =
                FlatStyle.Flat;

            btnAgregar.FlatAppearance.BorderSize =
                0;

            btnAgregar.Location =
                new Point(
                    435,
                    87);

            btnAgregar.Size =
                new Size(
                    190,
                    38);

            // =====================================================
            // LIMPIAR
            // =====================================================

            Button btnLimpiarProducto =
                new Button();

            btnLimpiarProducto.Name =
                "btnLimpiarProducto";

            btnLimpiarProducto.Text =
                "LIMPIAR";

            btnLimpiarProducto.BackColor =
                System.Drawing.Color.FromArgb(
                    92,
                    104,
                    108);

            btnLimpiarProducto.ForeColor =
                System.Drawing.Color.White;

            btnLimpiarProducto.FlatStyle =
                FlatStyle.Flat;

            btnLimpiarProducto.FlatAppearance.BorderSize =
                0;

            btnLimpiarProducto.Location =
                new Point(
                    640,
                    87);

            btnLimpiarProducto.Size =
                new Size(
                    100,
                    38);

            btnLimpiarProducto.Click +=
                btnLimpiarProducto_Click;

            pnlProducto.Controls.Add(
                lblProductoTitulo);

            pnlProducto.Controls.Add(
                lblCodigoProducto);

            pnlProducto.Controls.Add(
                txtCodigoProducto);

            pnlProducto.Controls.Add(
                btnBuscarProducto);

            pnlProducto.Controls.Add(
                lblNombreProducto);

            pnlProducto.Controls.Add(
                txtNombreProducto);

            pnlProducto.Controls.Add(
                lblPrecioProducto);

            pnlProducto.Controls.Add(
                txtPrecio);

            pnlProducto.Controls.Add(
                lblStockProducto);

            pnlProducto.Controls.Add(
                txtStock);

            pnlProducto.Controls.Add(
                lblCantidad);

            pnlProducto.Controls.Add(
                nudCantidad);

            pnlProducto.Controls.Add(
                btnAgregar);

            pnlProducto.Controls.Add(
                btnLimpiarProducto);

            // =====================================================
            // TABLA DETALLE
            // =====================================================

            dgvDetalle.Location =
                new Point(
                    25,
                    400);

            dgvDetalle.Size =
                new Size(
                    920,
                    150);

            dgvDetalle.BackgroundColor =
                System.Drawing.Color.White;

            dgvDetalle.BorderStyle =
                BorderStyle.FixedSingle;

            dgvDetalle.AllowUserToAddRows =
                false;

            dgvDetalle.AllowUserToDeleteRows =
                false;

            dgvDetalle.ReadOnly =
                true;

            dgvDetalle.RowHeadersVisible =
                false;

            dgvDetalle.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvDetalle.MultiSelect =
                false;

            dgvDetalle.AutoSizeRowsMode =
                DataGridViewAutoSizeRowsMode.None;

            dgvDetalle.AutoGenerateColumns =
                false;

            // =====================================================
            // COLUMNAS
            // =====================================================

            dgvDetalle.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Codigo",
                    HeaderText = "Código",
                    Width = 120
                });

            dgvDetalle.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Producto",
                    HeaderText = "Producto",
                    Width = 280
                });

            dgvDetalle.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Cantidad",
                    HeaderText = "Cantidad",
                    Width = 100
                });

            dgvDetalle.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Precio",
                    HeaderText = "Precio Unit.",
                    Width = 140
                });

            dgvDetalle.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = "Subtotal",
                    HeaderText = "Subtotal",
                    Width = 150
                });

            // =====================================================
            // QUITAR
            // =====================================================

            btnQuitar.Text =
                "QUITAR PRODUCTO";

            btnQuitar.BackColor =
                System.Drawing.Color.Firebrick;

            btnQuitar.ForeColor =
                System.Drawing.Color.White;

            btnQuitar.FlatStyle =
                FlatStyle.Flat;

            btnQuitar.FlatAppearance.BorderSize =
                0;

            btnQuitar.Location =
                new Point(
                    25,
                    565);

            btnQuitar.Size =
                new Size(
                    150,
                    38);

            // =====================================================
            // NUEVA
            // =====================================================

            btnNueva.Text =
                "NUEVA FACTURA";

            btnNueva.BackColor =
                System.Drawing.Color.SteelBlue;

            btnNueva.ForeColor =
                System.Drawing.Color.White;

            btnNueva.FlatStyle =
                FlatStyle.Flat;

            btnNueva.FlatAppearance.BorderSize =
                0;

            btnNueva.Location =
                new Point(
                    195,
                    565);

            btnNueva.Size =
                new Size(
                    145,
                    38);

            // =====================================================
            // GUARDAR
            // =====================================================

            btnGuardar.Text =
                "GUARDAR";

            btnGuardar.BackColor =
                System.Drawing.Color.DarkGreen;

            btnGuardar.ForeColor =
                System.Drawing.Color.White;

            btnGuardar.FlatStyle =
                FlatStyle.Flat;

            btnGuardar.FlatAppearance.BorderSize =
                0;

            btnGuardar.Location =
                new Point(
                    355,
                    565);

            btnGuardar.Size =
                new Size(
                    120,
                    38);

            // =====================================================
            // CANCELAR
            // =====================================================

            btnCancelar.Text =
                "CANCELAR";

            btnCancelar.BackColor =
                System.Drawing.Color.Gray;

            btnCancelar.ForeColor =
                System.Drawing.Color.White;

            btnCancelar.FlatStyle =
                FlatStyle.Flat;

            btnCancelar.FlatAppearance.BorderSize =
                0;

            btnCancelar.Location =
                new Point(
                    490,
                    565);

            btnCancelar.Size =
                new Size(
                    120,
                    38);

            // =====================================================
            // TOTALES
            // =====================================================

            pnlTotales.BackColor =
                System.Drawing.Color.White;

            pnlTotales.BorderStyle =
                BorderStyle.FixedSingle;

            pnlTotales.Location =
                new Point(
                    670,
                    565);

            pnlTotales.Size =
                new Size(
                    275,
                    110);

            lblSubtotal.AutoSize = true;

            lblSubtotal.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            lblSubtotal.Location =
                new Point(
                    15,
                    12);

            lblSubtotal.Text =
                "Subtotal: $0.00";

            lblIva.AutoSize = true;

            lblIva.Font =
                new Font(
                    "Segoe UI",
                    10F,
                    FontStyle.Bold);

            lblIva.Location =
                new Point(
                    15,
                    40);

            lblIva.Text =
                "IVA 15%: $0.00";

            lblTotal.AutoSize = true;

            lblTotal.Font =
                new Font(
                    "Segoe UI",
                    13F,
                    FontStyle.Bold);

            lblTotal.ForeColor =
                System.Drawing.Color.DarkRed;

            lblTotal.Location =
                new Point(
                    15,
                    68);

            lblTotal.Text =
                "TOTAL: $0.00";

            pnlTotales.Controls.Add(
                lblSubtotal);

            pnlTotales.Controls.Add(
                lblIva);

            pnlTotales.Controls.Add(
                lblTotal);

            // =====================================================
            // NUEVOS BOTONES
            // =====================================================

            // -----------------------------------------------------
            // VISTA PREVIA
            // -----------------------------------------------------

            btnVistaPrevia.Text =
                "VISTA PREVIA";

            btnVistaPrevia.BackColor =
                System.Drawing.Color.FromArgb(
                    52,
                    152,
                    219);

            btnVistaPrevia.ForeColor =
                System.Drawing.Color.White;

            btnVistaPrevia.FlatStyle =
                FlatStyle.Flat;

            btnVistaPrevia.FlatAppearance.BorderSize =
                0;

            btnVistaPrevia.Font =
                new Font(
                    "Segoe UI",
                    9F,
                    FontStyle.Bold);

            btnVistaPrevia.Location =
                new Point(
                    25,
                    620);

            btnVistaPrevia.Size =
                new Size(
                    145,
                    38);

            btnVistaPrevia.Cursor =
                Cursors.Hand;

            // -----------------------------------------------------
            // IMPRIMIR
            // -----------------------------------------------------

            btnImprimir.Text =
                "IMPRIMIR";

            btnImprimir.BackColor =
                System.Drawing.Color.FromArgb(
                    39,
                    174,
                    96);

            btnImprimir.ForeColor =
                System.Drawing.Color.White;

            btnImprimir.FlatStyle =
                FlatStyle.Flat;

            btnImprimir.FlatAppearance.BorderSize =
                0;

            btnImprimir.Font =
                new Font(
                    "Segoe UI",
                    9F,
                    FontStyle.Bold);

            btnImprimir.Location =
                new Point(
                    185,
                    620);

            btnImprimir.Size =
                new Size(
                    145,
                    38);

            btnImprimir.Cursor =
                Cursors.Hand;

            // -----------------------------------------------------
            // GUARDAR PDF
            // -----------------------------------------------------

            btnPDF.Text =
                "GUARDAR PDF";

            btnPDF.BackColor =
                System.Drawing.Color.FromArgb(
                    231,
                    76,
                    60);

            btnPDF.ForeColor =
                System.Drawing.Color.White;

            btnPDF.FlatStyle =
                FlatStyle.Flat;

            btnPDF.FlatAppearance.BorderSize =
                0;

            btnPDF.Font =
                new Font(
                    "Segoe UI",
                    9F,
                    FontStyle.Bold);

            btnPDF.Location =
                new Point(
                    345,
                    620);

            btnPDF.Size =
                new Size(
                    145,
                    38);

            btnPDF.Cursor =
                Cursors.Hand;

            // =====================================================
            // AGREGAR CONTROLES AL PRINCIPAL
            // =====================================================

            pnlPrincipal.Controls.Add(
                lblTitulo);

            pnlPrincipal.Controls.Add(
                lblSubtitulo);

            pnlPrincipal.Controls.Add(
                lblFecha);

            pnlPrincipal.Controls.Add(
                lblFechaValor);

            pnlPrincipal.Controls.Add(
                pnlCliente);

            pnlPrincipal.Controls.Add(
                pnlProducto);

            pnlPrincipal.Controls.Add(
                dgvDetalle);

            pnlPrincipal.Controls.Add(
                btnQuitar);

            pnlPrincipal.Controls.Add(
                btnNueva);

            pnlPrincipal.Controls.Add(
                btnGuardar);

            pnlPrincipal.Controls.Add(
                btnCancelar);

            pnlPrincipal.Controls.Add(
                pnlTotales);

            // NUEVOS BOTONES
            pnlPrincipal.Controls.Add(
                btnVistaPrevia);

            pnlPrincipal.Controls.Add(
                btnImprimir);

            pnlPrincipal.Controls.Add(
                btnPDF);

            // =====================================================
            // TRAER BOTONES AL FRENTE
            // =====================================================

            btnVistaPrevia.BringToFront();

            btnImprimir.BringToFront();

            btnPDF.BringToFront();

            // =====================================================
            // FORMULARIO
            // =====================================================

            Controls.Add(
                pnlPrincipal);

            Controls.Add(
                pnlLateral);

            ResumeLayout(false);
        }
    }
}