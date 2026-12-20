using Microsoft.Reporting.WinForms;
using Microsoft.ReportingServices.ReportProcessing.ReportObjectModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;

namespace DobleCinco_BarberanCastillo
{
    public partial class ReporteVenta : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["doble_cinco"].ConnectionString;

        // Perfil 3 = Vendedor: solo ve sus propias ventas y no tiene filtro por vendedor
        private bool EsVendedor => Models.Sesion.UsuarioActual.PerfilId == 3;

        public ReporteVenta()
        {
            InitializeComponent();
            Tema.Aplicar(this);
        }

        private void LVentas_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void CargarDatos()
        {
            using var conn = new SqlConnection(connectionString);
            // Selecciona solo las columnas que quieres mostrar y les pones alias para los headers
            string query = @"SELECT 
                        v.id_venta AS 'Nro Venta',
                        v.venta_fecha AS 'Fecha',
                        u.nombre_usuario + ' ' + u.apellido_usuario AS 'Vendedor',
                        c.nombre_cliente + ' ' + c.apellido_cliente AS 'Cliente'
                     FROM venta v
                     INNER JOIN usuario u ON u.id_usuario = v.id_usuarios
                     INNER JOIN cliente c ON c.id_cliente = v.id_cliente";

            List<SqlParameter> parametros = new List<SqlParameter>();

            if (EsVendedor)
            {
                query += " WHERE v.id_usuarios = @IdUsuario";
                parametros.Add(new SqlParameter("@IdUsuario", Models.Sesion.UsuarioActual.Id));
            }

            var da = new SqlDataAdapter(query, conn);

            if (parametros.Count > 0)
            {
                da.SelectCommand.Parameters.AddRange(parametros.ToArray());
            }

            var dt = new DataTable();
            da.Fill(dt);
            dgvVentas.DataSource = null;
            dgvVentas.DataSource = dt;
            AsegurarColumnaFactura();
            dgvVentas.Refresh();
        }

        // Deja la columna del botón "Descargar" siempre al final de la grilla.
        // Cada vez que se reasigna el DataSource, las columnas del DataTable se agregan
        // después de las existentes, por eso se quita y se vuelve a agregar.
        private void AsegurarColumnaFactura()
        {
            if (dgvVentas.Columns.Contains("DescargarFactura"))
                dgvVentas.Columns.Remove("DescargarFactura");

            dgvVentas.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "DescargarFactura",
                HeaderText = "Factura",
                Text = "Descargar",
                UseColumnTextForButtonValue = true,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            });
        }

        // Llena el combo con los vendedores que tienen ventas (solo para quien no es vendedor)
        private void CargarVendedores()
        {
            using var conn = new SqlConnection(connectionString);
            var da = new SqlDataAdapter(@"
                SELECT u.id_usuario AS Id,
                       u.nombre_usuario + ' ' + u.apellido_usuario AS Nombre
                FROM usuario u
                WHERE EXISTS (SELECT 1 FROM venta v WHERE v.id_usuarios = u.id_usuario)
                ORDER BY u.nombre_usuario, u.apellido_usuario", conn);

            var dt = new DataTable();
            da.Fill(dt);

            DataRow todos = dt.NewRow();
            todos["Id"] = 0;
            todos["Nombre"] = "Todos";
            dt.Rows.InsertAt(todos, 0);

            CBVendedor.DisplayMember = "Nombre";
            CBVendedor.ValueMember = "Id";
            CBVendedor.DataSource = dt;
            CBVendedor.SelectedIndex = 0;
        }

        private void bindingSource1_CurrentChanged(object sender, EventArgs e)
        {

        }

        private void ReporteVenta_Load(object sender, EventArgs e)
        {
            if (EsVendedor)
            {
                // El vendedor ve solo sus ventas: se oculta el filtro por vendedor
                label5.Visible = false;
                CBVendedor.Visible = false;
                BGenerar.Left = 440;
                BLimpiar.Left = BGenerar.Right + 10;
                panel3.Width = BLimpiar.Right + 20;
            }
            else
            {
                CargarVendedores();
            }

            CargarDatos();   // ya agrega la columna "Descargar" al final

            dgvVentas.CellClick += dgvVentas_CellClick;
        }

        private void BGenerar_Click(object sender, EventArgs e)
        {
            try
            {
                // Las fechas solo filtran si su casilla está tildada
                bool usarDesde = DTFechaDesde.Checked;
                bool usarHasta = DTFechaHasta.Checked;

                if (usarDesde && usarHasta && DTFechaDesde.Value.Date > DTFechaHasta.Value.Date)
                {
                    MessageBox.Show("La fecha \"Desde\" no puede ser posterior a la fecha \"Hasta\".",
                        "Filtro de fechas", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string query = @"SELECT 
                                    v.id_venta AS 'Nro Venta',
                                    v.venta_fecha AS 'Fecha',
                                    u.nombre_usuario + ' ' + u.apellido_usuario AS 'Vendedor',
                                    c.nombre_cliente + ' ' + c.apellido_cliente AS 'Cliente'
                                 FROM venta v
                                 INNER JOIN usuario u ON u.id_usuario = v.id_usuarios
                                 INNER JOIN cliente c ON c.id_cliente = v.id_cliente";

                List<string> condiciones = new();
                SqlCommand cmd = new SqlCommand();

                if (EsVendedor)
                {
                    // Vendedor: siempre solo sus propias ventas
                    condiciones.Add("v.id_usuarios = @IdUsuarioLogueado");
                    cmd.Parameters.AddWithValue("@IdUsuarioLogueado", Models.Sesion.UsuarioActual.Id);
                }
                else if (CBVendedor.SelectedValue != null && CBVendedor.SelectedValue is not DataRowView)
                {
                    // Gerente/otros: filtra por el vendedor elegido ("Todos" = sin filtro)
                    int idVendedor = Convert.ToInt32(CBVendedor.SelectedValue);
                    if (idVendedor > 0)
                    {
                        condiciones.Add("v.id_usuarios = @IdVendedor");
                        cmd.Parameters.AddWithValue("@IdVendedor", idVendedor);
                    }
                }

                if (usarDesde)
                {
                    condiciones.Add("v.venta_fecha >= @FechaDesde");
                    cmd.Parameters.AddWithValue("@FechaDesde", DTFechaDesde.Value.Date);
                }
                if (usarHasta)
                {
                    condiciones.Add("v.venta_fecha < @FechaHasta");
                    cmd.Parameters.AddWithValue("@FechaHasta", DTFechaHasta.Value.Date.AddDays(1));
                }
                if (condiciones.Count > 0)
                    query += " WHERE " + string.Join(" AND ", condiciones);

                cmd.CommandText = query;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    cmd.Connection = conn;
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvVentas.DataSource = dt;
                    AsegurarColumnaFactura();

                    if (dt.Rows.Count == 0)
                        MessageBox.Show("No se encontraron ventas con los filtros seleccionados.",
                            "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al buscar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Restablece los filtros y vuelve a mostrar todas las ventas (las propias si es vendedor)
        private void BLimpiar_Click(object sender, EventArgs e)
        {
            DTFechaDesde.Value = DateTime.Today;
            DTFechaHasta.Value = DateTime.Today;
            DTFechaDesde.Checked = false;   // sin filtro de fecha
            DTFechaHasta.Checked = false;

            if (!EsVendedor && CBVendedor.Items.Count > 0)
                CBVendedor.SelectedIndex = 0;   // "Todos"

            CargarDatos();
        }

        private void ChVentaPorProducto_Click(object sender, EventArgs e)
        {

        }

        private void dgvVentas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvVentas.Columns[e.ColumnIndex].Name == "DescargarFactura")
            {
                var idVenta = dgvVentas.Rows[e.RowIndex].Cells["Nro Venta"].Value;
                if (idVenta != null)
                {
                    int idCliente = ObtenerIdClientePorVenta(Convert.ToInt32(idVenta));
                    DescargarFacturaPDF(Convert.ToInt32(idVenta), idCliente);
                }
            }
        }

        private int ObtenerIdClientePorVenta(int idVenta)
        {
            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();
                using (var cmd = new SqlCommand("SELECT id_cliente FROM venta WHERE id_venta = @idVenta", conn))
                {
                    cmd.Parameters.AddWithValue("@idVenta", idVenta);
                    var result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
        }

        private void DescargarFacturaVenta(int idVenta, int idCliente)
        {
            // Aquí deberías reutilizar tu lógica existente para generar/descargar la factura
            // Por ejemplo, podrías mostrar el reporte o guardar el PDF
            // Ejemplo: Mostrar un MessageBox (reemplaza por tu lógica real)
            MessageBox.Show($"Descargando factura para venta #{idVenta}", "Descargar Factura", MessageBoxButtons.OK, MessageBoxIcon.Information);

            DescargarFacturaPDF(idVenta, idCliente); // Llama a la función para descargar el PDF
        }

        private void DescargarFacturaPDF(int idVenta, int idCliente)
        {
            string nombreCliente = "";
            string apellidoCliente = "";
            string dniCliente = "";
            string domicilioCliente = "";
            string telefonoCliente = "";
            List<(string Producto, int Cantidad, decimal Precio)> productos = new();

            using (var conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Datos del cliente
                using (var cmd = new SqlCommand("SELECT nombre_cliente, apellido_cliente, dni_cliente, domicilio_cliente, telefono_cliente FROM cliente WHERE id_cliente = @id", conn))
                {
                    cmd.Parameters.AddWithValue("@id", idCliente);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            nombreCliente = reader.GetString(0);
                            apellidoCliente = reader.GetString(1);
                            dniCliente = reader.GetValue(2).ToString();
                            domicilioCliente = reader.GetString(3);
                            telefonoCliente = reader.GetValue(4).ToString();
                        }
                    }
                }

                // Productos de la venta
                using (var cmd = new SqlCommand(
                    @"SELECT p.descripcion_producto, d.cantidad_detalle, d.precio_detalle
                      FROM detalle_ventas d
                      INNER JOIN producto p ON d.id_producto = p.id_producto
                      WHERE d.id_ventas = @idVenta", conn))
                {
                    cmd.Parameters.AddWithValue("@idVenta", idVenta);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            productos.Add((
                                reader.GetString(0),
                                reader.GetInt32(1),
                                Convert.ToDecimal(reader.GetValue(2))
                            ));
                        }
                    }
                }
            }

            // Crear el PDF
            SaveFileDialog saveFileDialog = new SaveFileDialog
            {
                Filter = "PDF files (*.pdf)|*.pdf",
                FileName = $"Factura_{idVenta}.pdf"
            };

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                using (FileStream fs = new FileStream(saveFileDialog.FileName, FileMode.Create))
                {
                    Document doc = new Document(PageSize.A4);
                    PdfWriter.GetInstance(doc, fs);
                    doc.Open();

                    doc.Add(new Paragraph("Factura de Venta"));
                    doc.Add(new Paragraph($"Fecha: {DateTime.Now:dd/MM/yyyy}"));
                    doc.Add(new Paragraph($"Cliente: {nombreCliente} {apellidoCliente}"));
                    doc.Add(new Paragraph($"DNI: {dniCliente}"));
                    doc.Add(new Paragraph($"Domicilio: {domicilioCliente}"));
                    doc.Add(new Paragraph($"Teléfono: {telefonoCliente}"));
                    doc.Add(new Paragraph(" "));

                    PdfPTable table = new PdfPTable(3);
                    table.AddCell("Producto");
                    table.AddCell("Cantidad");
                    table.AddCell("Precio");

                    decimal total = 0;
                    foreach (var item in productos)
                    {
                        table.AddCell(item.Producto);
                        table.AddCell(item.Cantidad.ToString());
                        table.AddCell(item.Precio.ToString("C"));
                        total += item.Precio * item.Cantidad;
                    }

                    doc.Add(table);
                    doc.Add(new Paragraph(" "));
                    doc.Add(new Paragraph($"Total: {total:C}"));

                    doc.Close();
                }

                MessageBox.Show("Factura PDF generada correctamente.", "PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private static readonly CultureInfo Ar = new CultureInfo("es-AR");

        // Se dispara al cambiar la fila seleccionada del listado
        private void dgvVentas_SelectionChanged(object sender, EventArgs e)
        {
            var fila = dgvVentas.CurrentRow;
            if (fila == null || !dgvVentas.Columns.Contains("Nro Venta") || fila.Cells["Nro Venta"].Value == null)
            {
                LimpiarDetalle();
                return;
            }

            int idVenta = Convert.ToInt32(fila.Cells["Nro Venta"].Value);

            LDetNro.Text = "#" + idVenta;
            LDetFecha.Text = Convert.ToDateTime(fila.Cells["Fecha"].Value).ToString("dd/MM/yyyy HH:mm");
            LDetVendedor.Text = fila.Cells["Vendedor"].Value?.ToString();
            LDetCliente.Text = fila.Cells["Cliente"].Value?.ToString();

            CargarDetalleVenta(idVenta);
        }

        private void CargarDetalleVenta(int idVenta)
        {
            dgvDetalle.Rows.Clear();
            decimal total = 0;

            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();
                using var cmd = new SqlCommand(@"
                    SELECT p.nombre_producto, d.cantidad_detalle, d.precio_detalle
                    FROM detalle_ventas d
                    INNER JOIN producto p ON p.id_producto = d.id_producto
                    WHERE d.id_ventas = @idVenta
                    ORDER BY p.nombre_producto", conn);
                cmd.Parameters.AddWithValue("@idVenta", idVenta);

                using var r = cmd.ExecuteReader();
                while (r.Read())
                {
                    string producto = r.GetString(0);
                    int cantidad = Convert.ToInt32(r.GetValue(1));
                    decimal precio = Convert.ToDecimal(r.GetValue(2));
                    decimal subtotal = cantidad * precio;
                    total += subtotal;

                    dgvDetalle.Rows.Add(producto, cantidad, precio.ToString("C0", Ar), subtotal.ToString("C0", Ar));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el detalle: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            LDetTotal.Text = total.ToString("C0", Ar);
            LDetVacio.Visible = false;
        }

        private void LimpiarDetalle()
        {
            LDetNro.Text = "";
            LDetFecha.Text = "";
            LDetVendedor.Text = "";
            LDetCliente.Text = "";
            LDetTotal.Text = "";
            dgvDetalle.Rows.Clear();
            LDetVacio.Visible = true;
        }
    }
}