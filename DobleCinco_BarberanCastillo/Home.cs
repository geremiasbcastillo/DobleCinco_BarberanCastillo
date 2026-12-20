using System.Configuration;
using System.Data.SqlClient;
using System.Globalization;
using System.Windows.Forms.DataVisualization.Charting;

namespace DobleCinco_BarberanCastillo
{
    public partial class Home : Form
    {
        private static readonly CultureInfo Ar = new CultureInfo("es-AR");
        private readonly string _cs = ConfigurationManager.ConnectionStrings["doble_cinco"].ConnectionString;

        private readonly string _nombre;
        private readonly string _rol;   // "Gerente", "Administrador" o "Vendedor"

        private const int UMBRAL_STOCK_BAJO = 5;

        // AJUSTAR: nombres de columna que no pude ver en tu código
        private const string COL_FECHA_VENTA = "v.venta_fecha";        // fecha de la tabla venta
        private const string COL_ID_VENTA = "v.id_venta";               // PK de venta
        private const string TABLA_USUARIOS = "usuario";
        private const string COL_NOMBRE_USUARIO = "(u.nombre_usuario + ' ' + u.apellido_usuario)";
        private int IdUsuarioActual => Models.Sesion.UsuarioActual?.Id ?? 0;
        private bool EsVendedor => _rol == "Vendedor";

        public Home(string nombre, string rol)
        {
            InitializeComponent();
            _nombre = nombre;
            _rol = rol;

            Load += Home_Load;
            BNuevaVenta.Click += BNuevaVenta_Click;
            BAgregarProducto.Click += BAgregarProducto_Click;
            BVerReportes.Click += BVerReportes_Click;
            BUsuarios.Click += BUsuarios_Click;
        }

        private void Home_Load(object? sender, EventArgs e)
        {
            LBienvenida.Text = $"Hola, {_nombre}";

            AplicarPermisos();
            ConfigurarGrillas();
            RefrescarTodo();
        }

        private void RefrescarTodo()
        {
            try
            {
                CargarResumen();
                CargarUltimasVentas();
                CargarStockBajo();
                CargarGrafico();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el inicio: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Permisos por rol ----------
        private void AplicarPermisos()
        {
            if (EsVendedor)
            {
                BVerReportes.Visible = false;
                BUsuarios.Visible = false;
                pKpi4.Visible = false;

                // La tarjeta de agotados ocupa el lugar de "Vendedor del mes"
                // y se quita la 5ta columna para no dejar hueco.
                tlpRoot.SetColumn(pKpi4, 4);
                tlpRoot.SetColumn(pKpi5, 3);
                for (int i = 0; i < 4; i++)
                    tlpRoot.ColumnStyles[i] = new ColumnStyle(SizeType.Percent, 25F);
                tlpRoot.ColumnStyles[4] = new ColumnStyle(SizeType.Absolute, 0F);
            }
        }

        // ---------- Grillas ----------
        private void ConfigurarGrillas()
        {
            dgvUltimasVentas.Columns.Clear();
            dgvUltimasVentas.Columns.Add("nro", "Nro Venta");
            dgvUltimasVentas.Columns.Add("fecha", "Fecha");
            dgvUltimasVentas.Columns.Add("vendedor", "Vendedor");
            dgvUltimasVentas.Columns.Add("cliente", "Cliente");
            dgvUltimasVentas.Columns.Add("monto", "Monto");

            dgvStockBajo.Columns.Clear();
            dgvStockBajo.Columns.Add("producto", "Producto");
            dgvStockBajo.Columns.Add("stock", "Stock");
            dgvStockBajo.Columns["stock"].FillWeight = 30;
        }

        // ---------- Datos ----------
        private void CargarResumen()
        {
            int cantidadHoy = 0, cantidadMes = 0, productosStockBajo = 0, productosAgotados = 0;
            decimal montoHoy = 0, montoMes = 0, montoVendedorMes = 0;
            string vendedorMes = "-";

            string filtroUsr = EsVendedor ? " AND v.id_usuarios = @usr" : "";
            string inicioMes = "DATEFROMPARTS(YEAR(GETDATE()), MONTH(GETDATE()), 1)";
            string esHoy = $"CAST({COL_FECHA_VENTA} AS date) = CAST(GETDATE() AS date)";

            using var conn = new SqlConnection(_cs);
            conn.Open();

            // Ventas de hoy y del mes
            string sql = $@"
                SELECT
                    COUNT(DISTINCT CASE WHEN {esHoy} THEN {COL_ID_VENTA} END),
                    ISNULL(SUM(CASE WHEN {esHoy} THEN d.cantidad_detalle * d.precio_detalle END), 0),
                    COUNT(DISTINCT {COL_ID_VENTA}),
                    ISNULL(SUM(d.cantidad_detalle * d.precio_detalle), 0)
                FROM venta v
                INNER JOIN detalle_ventas d ON d.id_ventas = {COL_ID_VENTA}
                WHERE {COL_FECHA_VENTA} >= {inicioMes} {filtroUsr}";
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (EsVendedor) cmd.Parameters.AddWithValue("@usr", IdUsuarioActual);
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    cantidadHoy = Convert.ToInt32(r.GetValue(0));
                    montoHoy = Convert.ToDecimal(r.GetValue(1));
                    cantidadMes = Convert.ToInt32(r.GetValue(2));
                    montoMes = Convert.ToDecimal(r.GetValue(3));
                }
            }

            // Productos con stock bajo (1..umbral) y productos agotados (0)
            using (var cmd = new SqlCommand(
                @"SELECT
                    ISNULL(SUM(CASE WHEN cantidad_producto > 0 AND cantidad_producto <= @umbral THEN 1 ELSE 0 END), 0),
                    ISNULL(SUM(CASE WHEN cantidad_producto <= 0 THEN 1 ELSE 0 END), 0)
                  FROM producto", conn))
            {
                cmd.Parameters.AddWithValue("@umbral", UMBRAL_STOCK_BAJO);
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    productosStockBajo = Convert.ToInt32(r.GetValue(0));
                    productosAgotados = Convert.ToInt32(r.GetValue(1));
                }
            }

            // Vendedor del mes (solo gerencia)
            if (!EsVendedor)
            {
                string sqlTop = $@"
                    SELECT TOP 1 {COL_NOMBRE_USUARIO}, SUM(d.cantidad_detalle * d.precio_detalle) AS total
                    FROM venta v
                    INNER JOIN detalle_ventas d ON d.id_ventas = {COL_ID_VENTA}
                    INNER JOIN {TABLA_USUARIOS} u ON u.id_usuario = v.id_usuarios
                    WHERE {COL_FECHA_VENTA} >= {inicioMes}
                    GROUP BY {COL_NOMBRE_USUARIO}
                    ORDER BY total DESC";
                using var cmd = new SqlCommand(sqlTop, conn);
                using var r = cmd.ExecuteReader();
                if (r.Read())
                {
                    vendedorMes = r.GetValue(0).ToString() ?? "-";
                    montoVendedorMes = Convert.ToDecimal(r.GetValue(1));
                }
            }

            LKpi1Valor.Text = cantidadHoy.ToString();
            LKpi1Detalle.Text = montoHoy.ToString("C0", Ar);

            LKpi2Valor.Text = cantidadMes.ToString();
            LKpi2Detalle.Text = montoMes.ToString("C0", Ar);

            LKpi3Valor.Text = productosStockBajo.ToString();

            LKpi4Valor.Text = vendedorMes;
            LKpi4Detalle.Text = montoVendedorMes > 0 ? montoVendedorMes.ToString("C0", Ar) : "Sin datos";

            LKpi5Valor.Text = productosAgotados.ToString();
            LKpi5Valor.ForeColor = productosAgotados > 0
                ? Color.FromArgb(220, 38, 38)
                : Color.FromArgb(20, 83, 45);
        }

        private void CargarUltimasVentas()
        {
            dgvUltimasVentas.Rows.Clear();

            string filtroUsr = EsVendedor ? "WHERE v.id_usuarios = @usr" : "";
            string sql = $@"
                SELECT TOP 5
                    {COL_ID_VENTA},
                    {COL_FECHA_VENTA},
                    {COL_NOMBRE_USUARIO},
                    c.nombre_cliente + ' ' + c.apellido_cliente,
                    ISNULL(SUM(d.cantidad_detalle * d.precio_detalle), 0)
                FROM venta v
                INNER JOIN {TABLA_USUARIOS} u ON u.id_usuario = v.id_usuarios
                INNER JOIN cliente c ON c.id_cliente = v.id_cliente
                LEFT JOIN detalle_ventas d ON d.id_ventas = {COL_ID_VENTA}
                {filtroUsr}
                GROUP BY {COL_ID_VENTA}, {COL_FECHA_VENTA}, {COL_NOMBRE_USUARIO}, c.nombre_cliente, c.apellido_cliente
                ORDER BY {COL_FECHA_VENTA} DESC, {COL_ID_VENTA} DESC";

            using var conn = new SqlConnection(_cs);
            conn.Open();
            using var cmd = new SqlCommand(sql, conn);
            if (EsVendedor) cmd.Parameters.AddWithValue("@usr", IdUsuarioActual);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                dgvUltimasVentas.Rows.Add(
                    r.GetValue(0),
                    Convert.ToDateTime(r.GetValue(1)).ToString("dd/MM/yyyy HH:mm"),
                    r.GetValue(2),
                    r.GetValue(3),
                    Convert.ToDecimal(r.GetValue(4)).ToString("C0", Ar));
            }
        }

        private void CargarStockBajo()
        {
            dgvStockBajo.Rows.Clear();

            using var conn = new SqlConnection(_cs);
            conn.Open();
            using var cmd = new SqlCommand(
                @"SELECT descripcion_producto, cantidad_producto
                  FROM producto
                  WHERE cantidad_producto <= @umbral
                  ORDER BY cantidad_producto, descripcion_producto", conn);
            cmd.Parameters.AddWithValue("@umbral", UMBRAL_STOCK_BAJO);
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                int idx = dgvStockBajo.Rows.Add(r.GetValue(0), r.GetValue(1));
                // Los agotados (stock 0) se resaltan en rojo
                if (Convert.ToInt32(r.GetValue(1)) <= 0)
                    dgvStockBajo.Rows[idx].DefaultCellStyle.ForeColor = Color.FromArgb(220, 38, 38);
            }
        }

        private void CargarGrafico()
        {
            Series serie = CHVentas7Dias.Series[0];
            serie.Points.Clear();
            serie.ChartType = SeriesChartType.Column;
            serie.IsValueShownAsLabel = true;
            serie.IsVisibleInLegend = false;

            string filtroUsr = EsVendedor ? " AND v.id_usuarios = @usr" : "";
            string sql = $@"
                SELECT CAST({COL_FECHA_VENTA} AS date) AS dia,
                       SUM(d.cantidad_detalle * d.precio_detalle)
                FROM venta v
                INNER JOIN detalle_ventas d ON d.id_ventas = {COL_ID_VENTA}
                WHERE CAST({COL_FECHA_VENTA} AS date) >= DATEADD(day, -6, CAST(GETDATE() AS date)) {filtroUsr}
                GROUP BY CAST({COL_FECHA_VENTA} AS date)";

            var montos = new Dictionary<DateTime, decimal>();
            using (var conn = new SqlConnection(_cs))
            {
                conn.Open();
                using var cmd = new SqlCommand(sql, conn);
                if (EsVendedor) cmd.Parameters.AddWithValue("@usr", IdUsuarioActual);
                using var r = cmd.ExecuteReader();
                while (r.Read())
                    montos[Convert.ToDateTime(r.GetValue(0)).Date] = Convert.ToDecimal(r.GetValue(1));
            }

            // Una barra por día, incluso los días sin ventas (valor 0)
            for (int i = 6; i >= 0; i--)
            {
                DateTime dia = DateTime.Today.AddDays(-i);
                montos.TryGetValue(dia, out decimal monto);
                serie.Points.AddXY(dia.ToString("dd/MM"), monto);
            }
        }

        // ---------- Navegación ----------
        private void Abrir(Form formulario)
        {
            formulario.ShowDialog(this);
            RefrescarTodo();
        }

        private void BNuevaVenta_Click(object? sender, EventArgs e) => Abrir(new Ventas());

        private void BAgregarProducto_Click(object? sender, EventArgs e) => Abrir(new Producto());

        private void BVerReportes_Click(object? sender, EventArgs e) => Abrir(new Reportes());

        private void BUsuarios_Click(object? sender, EventArgs e) => Abrir(new Usuarios());
    }
}