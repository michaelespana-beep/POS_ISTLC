using Controller_POS_ISTLC.Clases;
using Model_POS_ISTLC.Clases;
using System.Drawing;
using System.Drawing.Printing;
using System.Diagnostics;
using QuestPDF.Fluent;

namespace View_POS_ISTLC
{
    public partial class frmfacturas : Form
    {
        private readonly ClienteController clienteController =
            new ClienteController();

        private readonly ProductoController productoController =
            new ProductoController();

        private List<Cliente> clientes =
            new List<Cliente>();

        private List<Producto> productos =
            new List<Producto>();

        private Producto? productoSeleccionado;

        private decimal subtotal = 0;
        private decimal iva = 0;
        private decimal total = 0;

        private const decimal IVA = 0.15m;

        // =========================================================
        // IMPRESIÓN
        // =========================================================

        private readonly PrintDocument documentoImpresion =
            new PrintDocument();

        private PrintPreviewDialog vistaPrevia =
            new PrintPreviewDialog();

        // =========================================================
        // CONSTRUCTOR
        // =========================================================

        public frmfacturas()
        {
            InitializeComponent();

            // Licencia de QuestPDF
            QuestPDF.Settings.License =
                QuestPDF.Infrastructure.LicenseType.Community;

            ConfigurarEventos();

            ConfigurarImpresion();

            CargarClientes();

            CargarProductos();

            NuevaFactura();
        }

        // =========================================================
        // EVENTOS
        // =========================================================

        private void ConfigurarEventos()
        {
            cboCliente.SelectedIndexChanged +=
                cboCliente_SelectedIndexChanged;

            btnBuscarProducto.Click +=
                btnBuscarProducto_Click;

            btnAgregar.Click +=
                btnAgregar_Click;

            btnQuitar.Click +=
                btnQuitar_Click;

            btnNueva.Click +=
                btnNueva_Click;

            btnGuardar.Click +=
                btnGuardar_Click;

            btnCancelar.Click +=
                btnCancelar_Click;

            txtCodigoProducto.KeyDown +=
                txtCodigoProducto_KeyDown;

            // -----------------------------------------------------
            // NUEVOS BOTONES
            // -----------------------------------------------------

            btnVistaPrevia.Click +=
                btnVistaPrevia_Click;

            btnImprimir.Click +=
                btnImprimir_Click;

            btnPDF.Click +=
                btnPDF_Click;
        }

        // =========================================================
        // CONFIGURAR IMPRESIÓN
        // =========================================================

        private void ConfigurarImpresion()
        {
            documentoImpresion.DocumentName =
                "Factura POS ISTLC";

            documentoImpresion.PrintPage +=
                documentoImpresion_PrintPage;

            vistaPrevia.Document =
                documentoImpresion;

            vistaPrevia.Width = 1000;

            vistaPrevia.Height = 700;

            vistaPrevia.StartPosition =
                FormStartPosition.CenterScreen;
        }

        // =========================================================
        // CLIENTES
        // =========================================================

        private void CargarClientes()
        {
            try
            {
                clientes =
                    clienteController.ConsultarClientes();

                clientes = clientes
                    .Where(c =>
                        c.Estado.Equals(
                            "ACTIVO",
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();

                cboCliente.DataSource = null;

                cboCliente.DataSource =
                    clientes;

                cboCliente.DisplayMember =
                    "Nombres_Completos";

                cboCliente.ValueMember =
                    "Cedula";

                if (clientes.Count > 0)
                {
                    cboCliente.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los clientes.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // CLIENTE SELECCIONADO
        // =========================================================

        private void cboCliente_SelectedIndexChanged(
            object? sender,
            EventArgs e)
        {
            if (cboCliente.SelectedItem is Cliente cliente)
            {
                txtNombreCliente.Text =
                    cliente.Nombres_Completos;

                lblCedula.Text =
                    $"Cédula: {cliente.Cedula}";
            }
            else
            {
                txtNombreCliente.Clear();

                lblCedula.Text =
                    "Cédula:";
            }
        }

        // =========================================================
        // PRODUCTOS
        // =========================================================

        private void CargarProductos()
        {
            try
            {
                productos =
                    productoController.ConsultarProductos();

                productos = productos
                    .Where(p =>
                        p.Estado.Equals(
                            "ACTIVO",
                            StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudieron cargar los productos.\n\n" +
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // BUSCAR PRODUCTO POR CÓDIGO
        // =========================================================

        private void btnBuscarProducto_Click(
            object? sender,
            EventArgs e)
        {
            BuscarProductoPorCodigo();
        }

        private void txtCodigoProducto_KeyDown(
            object? sender,
            KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;

                BuscarProductoPorCodigo();
            }
        }

        private void BuscarProductoPorCodigo()
        {
            try
            {
                string codigo =
                    txtCodigoProducto.Text.Trim();

                if (string.IsNullOrWhiteSpace(codigo))
                {
                    MessageBox.Show(
                        "Ingrese el código del producto.",
                        "Producto",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtCodigoProducto.Focus();

                    return;
                }

                productoSeleccionado =
                    productos.FirstOrDefault(
                        p => p.Codigo.Equals(
                            codigo,
                            StringComparison.OrdinalIgnoreCase));

                if (productoSeleccionado == null)
                {
                    LimpiarDatosProducto();

                    MessageBox.Show(
                        $"No se encontró un producto con el código:\n\n{codigo}",
                        "Producto no encontrado",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtCodigoProducto.SelectAll();

                    txtCodigoProducto.Focus();

                    return;
                }

                txtNombreProducto.Text =
                    productoSeleccionado.Nombre;

                txtPrecio.Text =
                    productoSeleccionado.Precio.ToString("0.00");

                txtStock.Text =
                    productoSeleccionado.Stock.ToString();

                nudCantidad.Value = 1;

                nudCantidad.Maximum =
                    Math.Max(
                        1,
                        productoSeleccionado.Stock);

                nudCantidad.Focus();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // AGREGAR PRODUCTO
        // =========================================================

        private void btnAgregar_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                if (productoSeleccionado == null)
                {
                    MessageBox.Show(
                        "Primero busque un producto por código.",
                        "Factura",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    txtCodigoProducto.Focus();

                    return;
                }

                int cantidad =
                    Convert.ToInt32(nudCantidad.Value);

                if (cantidad <= 0)
                {
                    MessageBox.Show(
                        "La cantidad debe ser mayor que cero.",
                        "Factura",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (productoSeleccionado.Stock <= 0)
                {
                    MessageBox.Show(
                        "El producto no tiene stock disponible.",
                        "Stock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (cantidad >
                    productoSeleccionado.Stock)
                {
                    MessageBox.Show(
                        $"Stock insuficiente.\n\n" +
                        $"Producto: {productoSeleccionado.Nombre}\n" +
                        $"Stock disponible: {productoSeleccionado.Stock}",
                        "Stock",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                // -------------------------------------------------
                // VERIFICAR SI YA EXISTE
                // -------------------------------------------------

                foreach (DataGridViewRow fila
                    in dgvDetalle.Rows)
                {
                    string codigoExistente =
                        fila.Cells["Codigo"]
                            .Value?
                            .ToString() ?? "";

                    if (codigoExistente.Equals(
                        productoSeleccionado.Codigo,
                        StringComparison.OrdinalIgnoreCase))
                    {
                        int cantidadActual =
                            Convert.ToInt32(
                                fila.Cells["Cantidad"].Value);

                        int nuevaCantidad =
                            cantidadActual + cantidad;

                        if (nuevaCantidad >
                            productoSeleccionado.Stock)
                        {
                            MessageBox.Show(
                                $"No puede agregar esa cantidad.\n\n" +
                                $"Stock disponible: " +
                                $"{productoSeleccionado.Stock}",
                                "Stock",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);

                            return;
                        }

                        fila.Cells["Cantidad"].Value =
                            nuevaCantidad;

                        decimal nuevoSubtotal =
                            nuevaCantidad *
                            productoSeleccionado.Precio;

                        fila.Cells["Subtotal"].Value =
                            nuevoSubtotal.ToString("0.00");

                        CalcularTotales();

                        LimpiarDatosProducto();

                        return;
                    }
                }

                // -------------------------------------------------
                // NUEVA FILA
                // -------------------------------------------------

                decimal subtotalProducto =
                    cantidad *
                    productoSeleccionado.Precio;

                dgvDetalle.Rows.Add(
                    productoSeleccionado.Codigo,
                    productoSeleccionado.Nombre,
                    cantidad,
                    productoSeleccionado.Precio.ToString("0.00"),
                    subtotalProducto.ToString("0.00")
                );

                CalcularTotales();

                LimpiarDatosProducto();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // CALCULAR TOTALES
        // =========================================================

        private void CalcularTotales()
        {
            subtotal = 0;

            foreach (DataGridViewRow fila
                in dgvDetalle.Rows)
            {
                if (fila.Cells["Subtotal"].Value != null)
                {
                    decimal valor;

                    if (decimal.TryParse(
                        fila.Cells["Subtotal"]
                            .Value
                            .ToString(),
                        out valor))
                    {
                        subtotal += valor;
                    }
                }
            }

            iva =
                subtotal * IVA;

            total =
                subtotal + iva;

            lblSubtotal.Text =
                $"Subtotal: ${subtotal:0.00}";

            lblIva.Text =
                $"IVA 15%: ${iva:0.00}";

            lblTotal.Text =
                $"TOTAL: ${total:0.00}";
        }

        // =========================================================
        // QUITAR PRODUCTO
        // =========================================================

        private void btnQuitar_Click(
            object? sender,
            EventArgs e)
        {
            if (dgvDetalle.SelectedRows.Count == 0)
            {
                MessageBox.Show(
                    "Seleccione el producto que desea quitar.",
                    "Factura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (MessageBox.Show(
                "¿Desea quitar el producto seleccionado?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)
                != DialogResult.Yes)
            {
                return;
            }

            dgvDetalle.Rows.Remove(
                dgvDetalle.SelectedRows[0]);

            CalcularTotales();
        }

        // =========================================================
        // LIMPIAR PRODUCTO
        // =========================================================

        private void btnLimpiarProducto_Click(
            object? sender,
            EventArgs e)
        {
            LimpiarDatosProducto();
        }

        private void LimpiarDatosProducto()
        {
            txtCodigoProducto.Clear();

            txtNombreProducto.Clear();

            txtPrecio.Clear();

            txtStock.Clear();

            nudCantidad.Value = 1;

            nudCantidad.Maximum = 1000;

            productoSeleccionado = null;

            txtCodigoProducto.Focus();
        }

        // =========================================================
        // NUEVA FACTURA
        // =========================================================

        private void btnNueva_Click(
            object? sender,
            EventArgs e)
        {
            NuevaFactura();
        }

        private void NuevaFactura()
        {
            dgvDetalle.Rows.Clear();

            subtotal = 0;

            iva = 0;

            total = 0;

            lblSubtotal.Text =
                "Subtotal: $0.00";

            lblIva.Text =
                "IVA 15%: $0.00";

            lblTotal.Text =
                "TOTAL: $0.00";

            lblFechaValor.Text =
                DateTime.Now.ToString("dd/MM/yyyy");

            if (cboCliente.Items.Count > 0)
            {
                cboCliente.SelectedIndex = 0;
            }

            LimpiarDatosProducto();

            txtCodigoProducto.Focus();
        }

        // =========================================================
        // GUARDAR
        // =========================================================

        private void btnGuardar_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                if (cboCliente.SelectedItem
                    is not Cliente cliente)
                {
                    MessageBox.Show(
                        "Seleccione un cliente.",
                        "Factura",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                if (dgvDetalle.Rows.Count == 0)
                {
                    MessageBox.Show(
                        "Debe agregar al menos un producto.",
                        "Factura",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);

                    return;
                }

                CalcularTotales();

                MessageBox.Show(
                    $"Factura preparada correctamente.\n\n" +
                    $"Cliente: {cliente.Nombres_Completos}\n" +
                    $"Cédula: {cliente.Cedula}\n" +
                    $"Productos: {dgvDetalle.Rows.Count}\n" +
                    $"Subtotal: ${subtotal:0.00}\n" +
                    $"IVA 15%: ${iva:0.00}\n" +
                    $"TOTAL: ${total:0.00}",
                    "Factura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // CANCELAR
        // =========================================================

        private void btnCancelar_Click(
            object? sender,
            EventArgs e)
        {
            if (MessageBox.Show(
                "¿Desea cancelar la factura actual?",
                "Cancelar factura",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question)
                == DialogResult.Yes)
            {
                NuevaFactura();
            }
        }

        // =========================================================
        // VALIDAR FACTURA
        // =========================================================

        private bool ValidarFactura()
        {
            if (cboCliente.SelectedItem
                is not Cliente)
            {
                MessageBox.Show(
                    "Seleccione un cliente.",
                    "Factura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            if (dgvDetalle.Rows.Count == 0)
            {
                MessageBox.Show(
                    "Debe agregar al menos un producto.",
                    "Factura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return false;
            }

            CalcularTotales();

            return true;
        }

        // =========================================================
        // VISTA PREVIA
        // =========================================================

        private void btnVistaPrevia_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                if (!ValidarFactura())
                    return;

                vistaPrevia.Document =
                    documentoImpresion;

                vistaPrevia.ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo abrir la vista previa.\n\n" +
                    ex.Message,
                    "Vista previa",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // IMPRIMIR
        // =========================================================

        private void btnImprimir_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                if (!ValidarFactura())
                    return;

                using PrintDialog dialogo =
                    new PrintDialog();

                dialogo.Document =
                    documentoImpresion;

                dialogo.UseEXDialog = true;

                if (dialogo.ShowDialog(this)
                    == DialogResult.OK)
                {
                    documentoImpresion.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo imprimir la factura.\n\n" +
                    ex.Message,
                    "Imprimir",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // GUARDAR PDF
        // =========================================================

        private void btnPDF_Click(
            object? sender,
            EventArgs e)
        {
            try
            {
                if (!ValidarFactura())
                    return;

                using SaveFileDialog guardar =
                    new SaveFileDialog();

                guardar.Title =
                    "Guardar factura en PDF";

                guardar.Filter =
                    "Archivo PDF (*.pdf)|*.pdf";

                guardar.DefaultExt =
                    "pdf";

                guardar.AddExtension = true;

                string nombreCliente = "Cliente";

                if (cboCliente.SelectedItem
                    is Cliente cliente)
                {
                    nombreCliente =
                        LimpiarNombreArchivo(
                            cliente.Nombres_Completos);
                }

                guardar.FileName =
                    $"Factura_{nombreCliente}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";

                if (guardar.ShowDialog(this)
                    != DialogResult.OK)
                {
                    return;
                }

                string ruta =
                    guardar.FileName;

                GenerarPDF(ruta);

                MessageBox.Show(
                    "La factura se guardó correctamente.\n\n" +
                    $"Ubicación:\n{ruta}",
                    "PDF generado",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                if (File.Exists(ruta))
                {
                    DialogResult abrir =
                        MessageBox.Show(
                            "¿Desea abrir el PDF ahora?",
                            "PDF generado",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Question);

                    if (abrir == DialogResult.Yes)
                    {
                        Process.Start(
                            new ProcessStartInfo
                            {
                                FileName = ruta,
                                UseShellExecute = true
                            });
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo generar el PDF.\n\n" +
                    ex.Message,
                    "Error PDF",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // =========================================================
        // GENERAR PDF CON QUESTPDF
        // =========================================================

        private void GenerarPDF(string ruta)
        {
            Cliente? cliente =
                cboCliente.SelectedItem as Cliente;

            if (cliente == null)
            {
                throw new Exception(
                    "No se encontró el cliente seleccionado.");
            }

            string fecha =
                DateTime.Now.ToString("dd/MM/yyyy");

            QuestPDF.Fluent.Document
                .Create(documento =>
                {
                    documento.Page(
                        pagina =>
                        {
                            pagina.Size(
                                QuestPDF.Helpers.PageSizes.A4);

                            pagina.Margin(35);

                            pagina.DefaultTextStyle(
                                x => x.FontSize(10));

                            pagina.Header()
                                .Column(columna =>
                                {
                                    columna.Item()
                                        .AlignCenter()
                                        .Text("POS ISTLC")
                                        .FontSize(22)
                                        .Bold()
                                        .FontColor("#0F4C5C");

                                    columna.Item()
                                        .AlignCenter()
                                        .Text("FACTURA")
                                        .FontSize(16)
                                        .Bold();

                                    columna.Item()
                                        .PaddingTop(5)
                                        .LineHorizontal(1)
                                        .LineColor("#0F4C5C");
                                });

                            pagina.Content()
                                .PaddingTop(20)
                                .Column(columna =>
                                {
                                    // ---------------------------------
                                    // DATOS DE FACTURA
                                    // ---------------------------------

                                    columna.Item()
                                        .Row(fila =>
                                        {
                                            fila.RelativeItem()
                                                .Text(
                                                    $"Fecha: {fecha}");

                                            fila.RelativeItem()
                                                .AlignRight()
                                                .Text(
                                                    "Factura POS");
                                        });

                                    columna.Item()
                                        .PaddingTop(15)
                                        .Border(1)
                                        .BorderColor("#D0D0D0")
                                        .Padding(10)
                                        .Column(datos =>
                                        {
                                            datos.Item()
                                                .Text(
                                                    "DATOS DEL CLIENTE")
                                                .Bold()
                                                .FontSize(12)
                                                .FontColor("#0F4C5C");

                                            datos.Item()
                                                .PaddingTop(5)
                                                .Text(
                                                    $"Cliente: {cliente.Nombres_Completos}");

                                            datos.Item()
                                                .Text(
                                                    $"Cédula: {cliente.Cedula}");
                                        });

                                    // ---------------------------------
                                    // TABLA PRODUCTOS
                                    // ---------------------------------

                                    columna.Item()
                                        .PaddingTop(20)
                                        .Table(tabla =>
                                        {
                                            tabla.ColumnsDefinition(
                                                columnas =>
                                                {
                                                    columnas.ConstantColumn(75);
                                                    columnas.RelativeColumn(3);
                                                    columnas.ConstantColumn(60);
                                                    columnas.ConstantColumn(75);
                                                    columnas.ConstantColumn(80);
                                                });

                                            tabla.Header(encabezado =>
                                            {
                                                encabezado.Cell()
                                                    .Background("#0F4C5C")
                                                    .Padding(6)
                                                    .Text("Código")
                                                    .FontColor("#FFFFFF")
                                                    .Bold();

                                                encabezado.Cell()
                                                    .Background("#0F4C5C")
                                                    .Padding(6)
                                                    .Text("Producto")
                                                    .FontColor("#FFFFFF")
                                                    .Bold();

                                                encabezado.Cell()
                                                    .Background("#0F4C5C")
                                                    .Padding(6)
                                                    .Text("Cant.")
                                                    .FontColor("#FFFFFF")
                                                    .Bold();

                                                encabezado.Cell()
                                                    .Background("#0F4C5C")
                                                    .Padding(6)
                                                    .Text("Precio")
                                                    .FontColor("#FFFFFF")
                                                    .Bold();

                                                encabezado.Cell()
                                                    .Background("#0F4C5C")
                                                    .Padding(6)
                                                    .Text("Subtotal")
                                                    .FontColor("#FFFFFF")
                                                    .Bold();
                                            });

                                            foreach (DataGridViewRow fila
                                                in dgvDetalle.Rows)
                                            {
                                                string codigo =
                                                    fila.Cells["Codigo"]
                                                        .Value?
                                                        .ToString() ?? "";

                                                string producto =
                                                    fila.Cells["Producto"]
                                                        .Value?
                                                        .ToString() ?? "";

                                                string cantidad =
                                                    fila.Cells["Cantidad"]
                                                        .Value?
                                                        .ToString() ?? "0";

                                                string precio =
                                                    fila.Cells["Precio"]
                                                        .Value?
                                                        .ToString() ?? "0.00";

                                                string subtotalFila =
                                                    fila.Cells["Subtotal"]
                                                        .Value?
                                                        .ToString() ?? "0.00";

                                                tabla.Cell()
                                                    .BorderBottom(1)
                                                    .BorderColor("#DDDDDD")
                                                    .Padding(6)
                                                    .Text(codigo);

                                                tabla.Cell()
                                                    .BorderBottom(1)
                                                    .BorderColor("#DDDDDD")
                                                    .Padding(6)
                                                    .Text(producto);

                                                tabla.Cell()
                                                    .BorderBottom(1)
                                                    .BorderColor("#DDDDDD")
                                                    .Padding(6)
                                                    .Text(cantidad);

                                                tabla.Cell()
                                                    .BorderBottom(1)
                                                    .BorderColor("#DDDDDD")
                                                    .Padding(6)
                                                    .Text(
                                                        $"${precio}");

                                                tabla.Cell()
                                                    .BorderBottom(1)
                                                    .BorderColor("#DDDDDD")
                                                    .Padding(6)
                                                    .Text(
                                                        $"${subtotalFila}");
                                            }
                                        });

                                    // ---------------------------------
                                    // TOTALES
                                    // ---------------------------------

                                    columna.Item()
                                        .PaddingTop(20)
                                        .AlignRight()
                                        .Width(230)
                                        .Column(totales =>
                                        {
                                            totales.Item()
                                                .Text(
                                                    $"Subtotal: ${subtotal:0.00}")
                                                .Bold();

                                            totales.Item()
                                                .PaddingTop(5)
                                                .Text(
                                                    $"IVA 15%: ${iva:0.00}")
                                                .Bold();

                                            totales.Item()
                                                .PaddingTop(8)
                                                .BorderTop(1)
                                                .BorderColor("#0F4C5C")
                                                .PaddingTop(8)
                                                .Text(
                                                    $"TOTAL: ${total:0.00}")
                                                .FontSize(15)
                                                .Bold()
                                                .FontColor("#8B0000");
                                        });

                                    // ---------------------------------
                                    // PIE
                                    // ---------------------------------

                                    columna.Item()
                                        .PaddingTop(35)
                                        .AlignCenter()
                                        .Text(
                                            "Gracias por su compra")
                                        .Italic()
                                        .FontColor("#666666");
                                });

                            pagina.Footer()
                                .AlignCenter()
                                .Text(
                                    $"POS ISTLC - {DateTime.Now:dd/MM/yyyy HH:mm}");
                        });
                })
                .GeneratePdf(ruta);
        }

        // =========================================================
        // IMPRIMIR FACTURA
        // =========================================================

        private void documentoImpresion_PrintPage(
            object sender,
            PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;

            float x = 50;
            float y = 40;

            Font titulo =
                new Font(
                    "Arial",
                    20,
                    FontStyle.Bold);

            Font subtitulo =
                new Font(
                    "Arial",
                    12,
                    FontStyle.Bold);

            Font normal =
                new Font(
                    "Arial",
                    10,
                    FontStyle.Regular);

            Font negrita =
                new Font(
                    "Arial",
                    10,
                    FontStyle.Bold);

            Brush negro =
                System.Drawing.Brushes.Black;

            Pen linea =
                new Pen(
                    System.Drawing.Color.Black,
                    1);

            Cliente? cliente =
                cboCliente.SelectedItem as Cliente;

            // =====================================================
            // ENCABEZADO
            // =====================================================

            g.DrawString(
                "POS ISTLC",
                titulo,
                negro,
                x,
                y);

            y += 35;

            g.DrawString(
                "FACTURA",
                subtitulo,
                negro,
                x,
                y);

            g.DrawString(
                $"Fecha: {DateTime.Now:dd/MM/yyyy}",
                normal,
                negro,
                500,
                y);

            y += 30;

            g.DrawLine(
                linea,
                x,
                y,
                750,
                y);

            y += 20;

            // =====================================================
            // CLIENTE
            // =====================================================

            g.DrawString(
                "DATOS DEL CLIENTE",
                subtitulo,
                negro,
                x,
                y);

            y += 25;

            if (cliente != null)
            {
                g.DrawString(
                    $"Cliente: {cliente.Nombres_Completos}",
                    normal,
                    negro,
                    x,
                    y);

                y += 20;

                g.DrawString(
                    $"Cédula: {cliente.Cedula}",
                    normal,
                    negro,
                    x,
                    y);
            }

            y += 35;

            // =====================================================
            // TABLA
            // =====================================================

            g.DrawLine(
                linea,
                x,
                y,
                750,
                y);

            y += 10;

            g.DrawString(
                "Código",
                negrita,
                negro,
                x,
                y);

            g.DrawString(
                "Producto",
                negrita,
                negro,
                x + 100,
                y);

            g.DrawString(
                "Cant.",
                negrita,
                negro,
                x + 370,
                y);

            g.DrawString(
                "Precio",
                negrita,
                negro,
                x + 440,
                y);

            g.DrawString(
                "Subtotal",
                negrita,
                negro,
                x + 530,
                y);

            y += 25;

            g.DrawLine(
                linea,
                x,
                y,
                750,
                y);

            y += 10;

            // =====================================================
            // PRODUCTOS
            // =====================================================

            foreach (DataGridViewRow fila
                in dgvDetalle.Rows)
            {
                string codigo =
                    fila.Cells["Codigo"]
                        .Value?
                        .ToString() ?? "";

                string producto =
                    fila.Cells["Producto"]
                        .Value?
                        .ToString() ?? "";

                string cantidad =
                    fila.Cells["Cantidad"]
                        .Value?
                        .ToString() ?? "0";

                string precio =
                    fila.Cells["Precio"]
                        .Value?
                        .ToString() ?? "0.00";

                string subtotalFila =
                    fila.Cells["Subtotal"]
                        .Value?
                        .ToString() ?? "0.00";

                g.DrawString(
                    codigo,
                    normal,
                    negro,
                    x,
                    y);

                g.DrawString(
                    producto,
                    normal,
                    negro,
                    x + 100,
                    y);

                g.DrawString(
                    cantidad,
                    normal,
                    negro,
                    x + 370,
                    y);

                g.DrawString(
                    $"${precio}",
                    normal,
                    negro,
                    x + 440,
                    y);

                g.DrawString(
                    $"${subtotalFila}",
                    normal,
                    negro,
                    x + 530,
                    y);

                y += 25;
            }

            y += 15;

            g.DrawLine(
                linea,
                x + 400,
                y,
                750,
                y);

            y += 20;

            // =====================================================
            // TOTALES
            // =====================================================

            g.DrawString(
                $"Subtotal: ${subtotal:0.00}",
                negrita,
                negro,
                x + 400,
                y);

            y += 22;

            g.DrawString(
                $"IVA 15%: ${iva:0.00}",
                negrita,
                negro,
                x + 400,
                y);

            y += 25;

            g.DrawString(
                $"TOTAL: ${total:0.00}",
                new Font(
                    "Arial",
                    14,
                    FontStyle.Bold),
                System.Drawing.Brushes.DarkRed,
                x + 400,
                y);

            y += 45;

            g.DrawString(
                "Gracias por su compra",
                new Font(
                    "Arial",
                    10,
                    FontStyle.Italic),
                System.Drawing.Brushes.Gray,
                x + 250,
                y);

            e.HasMorePages = false;
        }

        // =========================================================
        // LIMPIAR NOMBRE PARA PDF
        // =========================================================

        private string LimpiarNombreArchivo(
            string nombre)
        {
            foreach (char caracter
                in Path.GetInvalidFileNameChars())
            {
                nombre =
                    nombre.Replace(
                        caracter.ToString(),
                        "");
            }

            return nombre.Trim();
        }
    }
}