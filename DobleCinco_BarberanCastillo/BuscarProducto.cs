using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DobleCinco_BarberanCastillo
{
    public partial class BuscarProducto : Form
    {
        public int IdProductoSeleccionado;
        public string DescripcionProducto;
        public decimal PrecioCostoProducto;
        public int CantidadSeleccionada;

        string connectionString = ConfigurationManager.ConnectionStrings["doble_cinco"].ConnectionString;
        private string filtro_nombre, filtro_id;

        // id, descripción, precio, cantidad
        public event Action<int, string, decimal, int> ProductoSeleccionado;

        public BuscarProducto(string filtroNombre, string filtroId)
        {
            InitializeComponent(); Tema.Aplicar(this);
            this.filtro_nombre = filtroNombre?.Trim() ?? "";
            this.filtro_id = filtroId?.Trim() ?? "";
        }

        private void BuscarProducto_Load(object sender, EventArgs e)
        {
            CargarProductos();
            dgvProductos.ReadOnly = true;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.MultiSelect = false;
            MostrarDetalle();
        }

        private void CargarProductos()
        {
            using (var conn = new SqlConnection(connectionString))
            {
                string query = @"SELECT id_producto AS [ID], 
                                        nombre_producto AS [Nombre],
                                        descripcion_producto AS [Descripción], 
                                        precio_producto AS [Precio],
                                        cantidad_producto AS [Cantidad]
                                 FROM Producto 
                                 WHERE id_estado = 1";

                try
                {
                    using var cmd = new SqlCommand();
                    cmd.Connection = conn;

                    if (!string.IsNullOrEmpty(this.filtro_id))
                    {
                        if (int.TryParse(this.filtro_id, out int idBuscado))
                        {
                            query += " AND id_producto = @filtro_id";
                            cmd.Parameters.AddWithValue("@filtro_id", idBuscado);
                        }
                        else
                        {
                            MessageBox.Show("El ID debe ser un número válido.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            dgvProductos.DataSource = null;
                            return;
                        }
                    }

                    if (!string.IsNullOrEmpty(this.filtro_nombre))
                    {
                        query += " AND nombre_producto LIKE @filtro_nombre";
                        cmd.Parameters.AddWithValue("@filtro_nombre", "%" + this.filtro_nombre + "%");
                    }

                    cmd.CommandText = query;
                    conn.Open();
                    var da = new SqlDataAdapter(cmd);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvProductos.DataSource = dt;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar productos: " + ex.Message, "Error");
                }
            }
        }

        // Rellena los campos de abajo con la fila seleccionada
        private void MostrarDetalle()
        {
            var fila = dgvProductos.CurrentRow;
            if (fila == null || fila.Cells["ID"].Value == null)
            {
                TBId.Clear();
                TBNombre.Clear();
                TBDescripcion.Clear();
                TBPrecio.Clear();
                TBStock.Clear();
                NUDCantidad.Enabled = false;
                BAceptar.Enabled = false;
                return;
            }

            int stock = Convert.ToInt32(fila.Cells["Cantidad"].Value);

            TBId.Text = fila.Cells["ID"].Value.ToString();
            TBNombre.Text = fila.Cells["Nombre"].Value?.ToString();
            TBDescripcion.Text = fila.Cells["Descripción"].Value?.ToString();
            TBPrecio.Text = Convert.ToDecimal(fila.Cells["Precio"].Value).ToString("N2");
            TBStock.Text = stock.ToString();

            bool hayStock = stock > 0;
            NUDCantidad.Enabled = hayStock;
            BAceptar.Enabled = hayStock;

            // El máximo de cantidad es el stock disponible
            NUDCantidad.Minimum = 1;
            NUDCantidad.Maximum = hayStock ? stock : 1;
            NUDCantidad.Value = 1;
        }

        private void dgvProductos_SelectionChanged(object sender, EventArgs e)
        {
            MostrarDetalle();
        }

        private void BAceptar_Click(object sender, EventArgs e)
        {
            var fila = dgvProductos.CurrentRow;
            if (fila == null || fila.Cells["ID"].Value == null)
            {
                MessageBox.Show("Por favor, seleccione un producto.", "Advertencia");
                return;
            }

            int stock = Convert.ToInt32(fila.Cells["Cantidad"].Value);
            int cantidad = (int)NUDCantidad.Value;

            if (cantidad <= 0)
            {
                MessageBox.Show("La cantidad debe ser mayor a cero.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cantidad > stock)
            {
                MessageBox.Show($"Stock insuficiente. Disponible: {stock}.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            IdProductoSeleccionado = Convert.ToInt32(fila.Cells["ID"].Value);
            DescripcionProducto = fila.Cells["Descripción"].Value.ToString();
            PrecioCostoProducto = Convert.ToDecimal(fila.Cells["Precio"].Value);
            CantidadSeleccionada = cantidad;

            ProductoSeleccionado?.Invoke(IdProductoSeleccionado, DescripcionProducto, PrecioCostoProducto, CantidadSeleccionada);

            this.Close();
        }

        private void BCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Doble clic: lleva el foco a la cantidad para editarla
        private void dgvProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && NUDCantidad.Enabled)
            {
                NUDCantidad.Focus();
                NUDCantidad.Select(0, NUDCantidad.Text.Length);
            }
        }
    }
}