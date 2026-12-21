using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace DobleCinco_BarberanCastillo
{
    public partial class Producto : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["doble_cinco"].ConnectionString;
        private static readonly CultureInfo Ar = new CultureInfo("es-AR");
        private const int UMBRAL_STOCK_BAJO = 5;

        int idSeleccionado = 0;
        private string accionActual = ""; // "agregar", "modificar", "eliminar"

        public Producto()
        {
            InitializeComponent();
            Tema.Aplicar(this);
        }

        // ---------- Carga ----------
        private void Producto_Load(object sender, EventArgs e)
        {
            try
            {
                using var conn = new SqlConnection(connectionString);
                var da = new SqlDataAdapter("SELECT id_categoria, nombre_categoria FROM categoria", conn);
                var dt = new DataTable();
                da.Fill(dt);

                // Combo del formulario: usa solo las categorías reales
                CBCategoria.DisplayMember = "nombre_categoria";
                CBCategoria.ValueMember = "id_categoria";
                CBCategoria.DataSource = dt.Copy();
                CBCategoria.SelectedIndex = -1;

                // Combo del filtro: agrega "Todas" (id = 0) al principio para poder limpiar sin bug de DataSource
                var filaTodas = dt.NewRow();
                filaTodas["id_categoria"] = 0;
                filaTodas["nombre_categoria"] = "Todas";
                dt.Rows.InsertAt(filaTodas, 0);

                comboBox1.DisplayMember = "nombre_categoria";
                comboBox1.ValueMember = "id_categoria";
                comboBox1.DataSource = dt;
                comboBox1.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorías: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            CBStockEstado.SelectedIndex = 0;
            CargarProductos();
            EstadoInicial();
        }

        // Carga la grilla aplicando los filtros de arriba (si están vacíos, trae todo)
        private void CargarProductos()
        {
            string nombreFiltro = textBox1.Text.Trim();
            int categoriaFiltro = (comboBox1.SelectedIndex > 0 && comboBox1.SelectedValue != null && int.TryParse(comboBox1.SelectedValue.ToString(), out int cat)) ? cat : 0;
            int nivelStockFiltro = CBStockEstado.SelectedIndex; // 0: Todos, 1: Sin stock (0), 2: Bajo (1-5), 3: Normal (>5)

            var sql = new StringBuilder(@"
                SELECT p.id_producto, p.nombre_producto, p.descripcion_producto,
                       p.precio_producto, p.cantidad_producto,
                       p.id_categoria, c.nombre_categoria, p.id_estado
                FROM producto p
                LEFT JOIN categoria c ON c.id_categoria = p.id_categoria
                WHERE 1 = 1");

            using var cmd = new SqlCommand();

            if (!string.IsNullOrEmpty(nombreFiltro))
            {
                sql.Append(" AND p.nombre_producto LIKE @Nombre");
                cmd.Parameters.AddWithValue("@Nombre", "%" + nombreFiltro + "%");
            }
            if (categoriaFiltro > 0)
            {
                sql.Append(" AND p.id_categoria = @Categoria");
                cmd.Parameters.AddWithValue("@Categoria", categoriaFiltro);
            }
            switch (nivelStockFiltro)
            {
                case 1: // Sin stock (0)
                    sql.Append(" AND p.cantidad_producto = 0");
                    break;
                case 2: // Stock bajo (1 a 5)
                    sql.Append(" AND p.cantidad_producto > 0 AND p.cantidad_producto <= @UmbralStock");
                    cmd.Parameters.AddWithValue("@UmbralStock", UMBRAL_STOCK_BAJO);
                    break;
                case 3: // Stock normal (> 5)
                    sql.Append(" AND p.cantidad_producto > @UmbralStock");
                    cmd.Parameters.AddWithValue("@UmbralStock", UMBRAL_STOCK_BAJO);
                    break;
            }
            sql.Append(" ORDER BY p.id_producto");

            try
            {
                using var conn = new SqlConnection(connectionString);
                cmd.Connection = conn;
                cmd.CommandText = sql.ToString();
                var dt = new DataTable();
                new SqlDataAdapter(cmd).Fill(dt);
                dataGridView1.DataSource = dt;
                dataGridView1.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ---------- Estado de la pantalla ----------
        private void EstadoInicial()
        {
            HabilitarCampos(false);
            BProducto_agregar.Enabled = true;
            BModificar.Enabled = idSeleccionado > 0;
            BEliminar.Enabled = idSeleccionado > 0;
            BAceptar.Enabled = false;
            BCancelar.Enabled = false;
        }

        private void EstadoAccion(bool editaCampos)
        {
            HabilitarCampos(editaCampos);
            BProducto_agregar.Enabled = false;
            BModificar.Enabled = false;
            BEliminar.Enabled = false;
            BAceptar.Enabled = true;
            BCancelar.Enabled = true;
        }

        private void HabilitarCampos(bool habilitar)
        {
            TBNombre.Enabled = habilitar;
            TBDescripcion.Enabled = habilitar;
            TBVenta.Enabled = habilitar;
            TBStock.Enabled = habilitar;
            CBCategoria.Enabled = habilitar;
        }

        private void LimpiarCampos()
        {
            TBNombre.Clear();
            TBDescripcion.Clear();
            TBVenta.Clear();
            TBStock.Clear();
            CBCategoria.SelectedIndex = -1;
            idSeleccionado = 0;
        }

        private void Finalizar()
        {
            LimpiarCampos();
            accionActual = "";
            EstadoInicial();
            CargarProductos();
        }

        // ---------- Selección en la grilla ----------
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Mientras hay una acción en curso no se cambia el producto elegido
            if (e.RowIndex < 0 || accionActual != "") return;

            var fila = dataGridView1.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["id_producto"].Value);
            TBNombre.Text = fila.Cells["nombre_producto"].Value?.ToString();
            TBDescripcion.Text = fila.Cells["descripcion_producto"].Value?.ToString();
            TBVenta.Text = Convert.ToDecimal(fila.Cells["precio_producto"].Value).ToString("0.##", Ar);
            TBStock.Text = fila.Cells["producto_stock"].Value?.ToString();
            CBCategoria.SelectedValue = Convert.ToInt32(fila.Cells["id_categoria"].Value);
            BModificar.Enabled = true;
            BEliminar.Enabled = true;
        }

        // Productos dados de baja o sin stock (0) en rojo; stock bajo (<= 5) en amarillo
        private void dataGridView1_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var fila = dataGridView1.Rows[e.RowIndex];
            var celdaEstado = fila.Cells["id_estado"].Value;
            var celdaStock = fila.Cells["producto_stock"].Value;

            bool dadoDeBaja = celdaEstado != null && int.TryParse(celdaEstado.ToString(), out int estado) && estado == 0;
            int stock = -1;
            bool tieneStock = celdaStock != null && int.TryParse(celdaStock.ToString(), out stock);

            if (dadoDeBaja || (tieneStock && stock == 0))
            {
                fila.DefaultCellStyle.BackColor = Color.DarkRed;
                fila.DefaultCellStyle.ForeColor = Color.White;
            }
            else if (tieneStock && stock <= UMBRAL_STOCK_BAJO)
            {
                fila.DefaultCellStyle.BackColor = Color.FromArgb(254, 240, 138);
                fila.DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        // ---------- Botones de acción ----------
        private void BProducto_agregar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            accionActual = "agregar";
            EstadoAccion(true);
            TBNombre.Focus();
        }

        private void BModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un producto de la grilla para modificar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            accionActual = "modificar";
            EstadoAccion(true);
            TBNombre.Focus();
        }

        private void BEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un producto de la grilla.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            accionActual = "eliminar";
            EstadoAccion(false); // los campos quedan bloqueados, solo se confirma
        }

        private void BCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            accionActual = "";
            dataGridView1.ClearSelection();
            EstadoInicial();
        }

        private void BAceptar_Click(object sender, EventArgs e)
        {
            bool ok;
            switch (accionActual)
            {
                case "agregar": ok = AgregarProducto(); break;
                case "modificar": ok = ModificarProducto(); break;
                case "eliminar": ok = CambiarEstadoProducto(); break;
                default:
                    MessageBox.Show("No se ha seleccionado ninguna acción.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            // Si falló una validación se queda editando para corregir
            if (ok) Finalizar();
        }

        // ---------- Operaciones ----------
        private bool AgregarProducto()
        {
            if (!ValidarCampos(out decimal precio, out int stock, out int categoria)) return false;

            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                // imagen_producto es NOT NULL en la BD: se guarda vacía
                using var cmd = new SqlCommand(@"
                    INSERT INTO producto
                        (descripcion_producto, nombre_producto, precio_producto, cantidad_producto, imagen_producto, id_estado, id_categoria)
                    VALUES (@Descripcion, @Nombre, @Precio, @Cantidad, '', 1, @Categoria)", conn);
                cmd.Parameters.AddWithValue("@Descripcion", TBDescripcion.Text.Trim());
                cmd.Parameters.AddWithValue("@Nombre", TBNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@Precio", precio);
                cmd.Parameters.AddWithValue("@Cantidad", stock);
                cmd.Parameters.AddWithValue("@Categoria", categoria);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Producto agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ModificarProducto()
        {
            if (!ValidarCampos(out decimal precio, out int stock, out int categoria)) return false;

            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                using var cmd = new SqlCommand(@"
                    UPDATE producto
                    SET nombre_producto = @Nombre,
                        descripcion_producto = @Descripcion,
                        precio_producto = @Precio,
                        cantidad_producto = @Cantidad,
                        id_categoria = @Categoria
                    WHERE id_producto = @Id", conn);
                cmd.Parameters.AddWithValue("@Nombre", TBNombre.Text.Trim());
                cmd.Parameters.AddWithValue("@Descripcion", TBDescripcion.Text.Trim());
                cmd.Parameters.AddWithValue("@Precio", precio);
                cmd.Parameters.AddWithValue("@Cantidad", stock);
                cmd.Parameters.AddWithValue("@Categoria", categoria);
                cmd.Parameters.AddWithValue("@Id", idSeleccionado);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Producto modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar producto: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // Baja lógica: alterna id_estado entre 1 (activo) y 0 (baja)
        private bool CambiarEstadoProducto()
        {
            try
            {
                using var conn = new SqlConnection(connectionString);
                conn.Open();

                int estadoActual;
                using (var cmd = new SqlCommand("SELECT id_estado FROM producto WHERE id_producto = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Id", idSeleccionado);
                    var r = cmd.ExecuteScalar();
                    if (r == null)
                    {
                        MessageBox.Show("El producto ya no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return true; // refresca la grilla
                    }
                    estadoActual = Convert.ToInt32(r);
                }

                int nuevoEstado = estadoActual == 1 ? 0 : 1;
                string accion = nuevoEstado == 0 ? "baja" : "alta";

                var confirmar = MessageBox.Show($"¿Dar de {accion} el producto \"{TBNombre.Text}\"?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmar != DialogResult.Yes) return false;

                using (var cmd = new SqlCommand("UPDATE producto SET id_estado = @Estado WHERE id_producto = @Id", conn))
                {
                    cmd.Parameters.AddWithValue("@Estado", nuevoEstado);
                    cmd.Parameters.AddWithValue("@Id", idSeleccionado);
                    cmd.ExecuteNonQuery();
                }
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cambiar el estado: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        // ---------- Validaciones ----------
        private bool ValidarCampos(out decimal precio, out int stock, out int categoria)
        {
            precio = 0; stock = 0; categoria = 0;

            if (string.IsNullOrWhiteSpace(TBNombre.Text) ||
                string.IsNullOrWhiteSpace(TBDescripcion.Text) ||
                string.IsNullOrWhiteSpace(TBVenta.Text) ||
                string.IsNullOrWhiteSpace(TBStock.Text) ||
                CBCategoria.SelectedValue == null)
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            // Acepta coma o punto como separador decimal
            if (!decimal.TryParse(TBVenta.Text.Trim().Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out precio) || precio <= 0)
            {
                MessageBox.Show("Ingrese un precio válido mayor a cero.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TBVenta.Focus();
                return false;
            }

            if (!int.TryParse(TBStock.Text.Trim(), out stock) || stock < 0)
            {
                MessageBox.Show("Ingrese un stock válido (0 o más).", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TBStock.Focus();
                return false;
            }

            categoria = Convert.ToInt32(CBCategoria.SelectedValue);

            // Nombre duplicado (ignorando el propio producto al modificar)
            using var conn = new SqlConnection(connectionString);
            conn.Open();
            using var cmd = new SqlCommand("SELECT COUNT(*) FROM producto WHERE nombre_producto = @Nombre AND id_producto <> @Id", conn);
            cmd.Parameters.AddWithValue("@Nombre", TBNombre.Text.Trim());
            cmd.Parameters.AddWithValue("@Id", idSeleccionado);
            if ((int)cmd.ExecuteScalar() > 0)
            {
                MessageBox.Show("Ya existe un producto con ese nombre.", "Nombre duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TBNombre.Focus();
                return false;
            }

            return true;
        }

        // ---------- Filtros ----------
        private void button1_Click(object sender, EventArgs e)
        {
            CargarProductos();
            if (accionActual == "")
            {
                LimpiarCampos();
                EstadoInicial();
            }
        }

        private void BLimpiar_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;
            CBStockEstado.SelectedIndex = 0;
            CargarProductos();
            if (accionActual == "")
            {
                LimpiarCampos();
                EstadoInicial();
            }
        }

        // ---------- Validación de teclas ----------
        private void TBStock_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }

        private void TBVenta_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != '.')
                e.Handled = true;
        }
    }
}