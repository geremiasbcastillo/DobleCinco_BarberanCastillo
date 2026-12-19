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
        // Propiedades públicas para devolver los datos del producto seleccionado
        public int IdProductoSeleccionado;
        public string DescripcionProducto;
        public decimal PrecioCostoProducto;

        string connectionString = ConfigurationManager.ConnectionStrings["doble_cinco"].ConnectionString;
        private string filtro_nombre, filtro_id;

        public BuscarProducto(string filtroNombre, string filtroId)
        {
            InitializeComponent();            Tema.Aplicar(this);
            this.filtro_nombre = filtroNombre?.Trim() ?? "";
            this.filtro_id = filtroId?.Trim() ?? "";
        }

        private void BuscarProducto_Load(object sender, EventArgs e)
        {
            CargarProductos();
            // Configurar el DataGridView para que no se puedan editar las celdas y se seleccione la fila completa
            dgvProductos.ReadOnly = true;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.MultiSelect = false;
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

        public event Action<int, string, decimal> ProductoSeleccionado;

        private void BAceptar_Click(object sender, EventArgs e)
        {
            if (dgvProductos.CurrentRow != null)
            {
                var fila = dgvProductos.CurrentRow;
                IdProductoSeleccionado = Convert.ToInt32(fila.Cells["ID"].Value);
                DescripcionProducto = fila.Cells["Descripción"].Value.ToString();
                PrecioCostoProducto = Convert.ToDecimal(fila.Cells["Precio"].Value);

                // Dispara el evento
                ProductoSeleccionado?.Invoke(IdProductoSeleccionado, DescripcionProducto, PrecioCostoProducto);

                this.Close();
            }
            else
            {
                MessageBox.Show("Por favor, seleccione un producto.", "Advertencia");
            }
        }

        private void BCancelar_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Para mejorar la experiencia, si el usuario hace doble clic, también se selecciona
        private void dgvProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Asegurarse de que no hizo clic en el encabezado
            {
                BAceptar.PerformClick();
            }
        }
    }
}
