using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DobleCinco_BarberanCastillo
{
    public partial class Clientes : Form
    {
        private readonly string connectionString = ConfigurationManager.ConnectionStrings["doble_cinco"].ConnectionString;
        private int idSeleccionado = 0;
        private string accionActual = ""; // "agregar", "modificar"

        public Clientes()
        {
            InitializeComponent();
            Tema.Aplicar(this);
        }

        private void Clientes_Load(object sender, EventArgs e)
        {
            CargarDatos();
        }

        private void CargarDatos()
        {
            try
            {
                using var conn = new SqlConnection(connectionString);
                string query = @"SELECT
                                    id_cliente AS [ID],
                                    nombre_cliente AS [Nombre],
                                    apellido_cliente AS [Apellido],
                                    dni_cliente AS [DNI],
                                    domicilio_cliente AS [Domicilio],
                                    telefono_cliente AS [Teléfono]
                                 FROM Cliente
                                 ORDER BY id_cliente DESC";

                var da = new SqlDataAdapter(query, conn);
                var dt = new DataTable();
                da.Fill(dt);
                dgvClientes.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SetModoEdicion(bool editando)
        {
            TNombre.Enabled = editando;
            TApellido.Enabled = editando;
            TDni.Enabled = editando;
            TDomicilio.Enabled = editando;
            TTelefono.Enabled = editando;

            BAgregar.Enabled = !editando;
            BModificar.Enabled = !editando;
            BEliminar.Enabled = !editando;
            BAceptar.Enabled = editando;
            BCancelar.Enabled = editando;
        }

        private void LimpiarCampos()
        {
            TNombre.Clear();
            TApellido.Clear();
            TDni.Clear();
            TDomicilio.Clear();
            TTelefono.Clear();
            idSeleccionado = 0;
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrWhiteSpace(TNombre.Text) ||
                string.IsNullOrWhiteSpace(TApellido.Text) ||
                string.IsNullOrWhiteSpace(TDni.Text) ||
                string.IsNullOrWhiteSpace(TDomicilio.Text) ||
                string.IsNullOrWhiteSpace(TTelefono.Text))
            {
                MessageBox.Show("Todos los campos son obligatorios.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void BAgregar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            accionActual = "agregar";
            SetModoEdicion(true);
            TNombre.Focus();
        }

        private void BModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un cliente de la grilla para modificar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            accionActual = "modificar";
            SetModoEdicion(true);
            TNombre.Focus();
        }

        private void BEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un cliente de la grilla para eliminar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirmacion = MessageBox.Show(
                $"¿Está seguro de que desea eliminar al cliente {TNombre.Text} {TApellido.Text}?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirmacion != DialogResult.Yes) return;

            using var conn = new SqlConnection(connectionString);
            try
            {
                string query = "DELETE FROM Cliente WHERE id_cliente = @Id";
                using var cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Id", idSeleccionado);

                conn.Open();
                cmd.ExecuteNonQuery();

                MessageBox.Show("Cliente eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                CargarDatos();
            }
            catch (SqlException ex) when (ex.Number == 547)
            {
                MessageBox.Show("No se puede eliminar este cliente porque tiene ventas registradas.", "No permitido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al eliminar cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BAceptar_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            switch (accionActual)
            {
                case "agregar":
                    AgregarCliente();
                    break;
                case "modificar":
                    ModificarCliente();
                    break;
                default:
                    MessageBox.Show("No se ha seleccionado ninguna acción.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }
        }

        private void BCancelar_Click(object sender, EventArgs e)
        {
            SetModoEdicion(false);
            LimpiarCampos();
            accionActual = "";
        }

        private void AgregarCliente()
        {
            using var conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();

                using (var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Cliente WHERE dni_cliente = @Dni", conn))
                {
                    checkCmd.Parameters.AddWithValue("@Dni", TDni.Text.Trim());
                    if ((int)checkCmd.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("El DNI ingresado ya está registrado. Por favor, ingrese uno diferente.", "DNI duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        TDni.Focus();
                        return;
                    }
                }

                string query = @"INSERT INTO Cliente (nombre_cliente, apellido_cliente, dni_cliente, domicilio_cliente, telefono_cliente)
                                 VALUES (@Nombre, @Apellido, @Dni, @Domicilio, @Telefono)";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nombre", TNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@Apellido", TApellido.Text.Trim());
                    cmd.Parameters.AddWithValue("@Dni", TDni.Text.Trim());
                    cmd.Parameters.AddWithValue("@Domicilio", TDomicilio.Text.Trim());
                    cmd.Parameters.AddWithValue("@Telefono", TTelefono.Text.Trim());
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Cliente agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                SetModoEdicion(false);
                accionActual = "";
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ModificarCliente()
        {
            using var conn = new SqlConnection(connectionString);
            try
            {
                conn.Open();

                using (var checkCmd = new SqlCommand("SELECT COUNT(*) FROM Cliente WHERE dni_cliente = @Dni AND id_cliente != @Id", conn))
                {
                    checkCmd.Parameters.AddWithValue("@Dni", TDni.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Id", idSeleccionado);
                    if ((int)checkCmd.ExecuteScalar() > 0)
                    {
                        MessageBox.Show("El DNI ingresado ya pertenece a otro cliente.", "DNI duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        TDni.Focus();
                        return;
                    }
                }

                string query = @"UPDATE Cliente
                                 SET nombre_cliente = @Nombre,
                                     apellido_cliente = @Apellido,
                                     dni_cliente = @Dni,
                                     domicilio_cliente = @Domicilio,
                                     telefono_cliente = @Telefono
                                 WHERE id_cliente = @Id";
                using (var cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Nombre", TNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@Apellido", TApellido.Text.Trim());
                    cmd.Parameters.AddWithValue("@Dni", TDni.Text.Trim());
                    cmd.Parameters.AddWithValue("@Domicilio", TDomicilio.Text.Trim());
                    cmd.Parameters.AddWithValue("@Telefono", TTelefono.Text.Trim());
                    cmd.Parameters.AddWithValue("@Id", idSeleccionado);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Cliente modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LimpiarCampos();
                SetModoEdicion(false);
                accionActual = "";
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvClientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || !string.IsNullOrEmpty(accionActual)) return;

            var fila = dgvClientes.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["ID"].Value);
            TNombre.Text = fila.Cells["Nombre"].Value?.ToString() ?? "";
            TApellido.Text = fila.Cells["Apellido"].Value?.ToString() ?? "";
            TDni.Text = fila.Cells["DNI"].Value?.ToString() ?? "";
            TDomicilio.Text = fila.Cells["Domicilio"].Value?.ToString() ?? "";
            TTelefono.Text = fila.Cells["Teléfono"].Value?.ToString() ?? "";
        }

        private void BBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombreFiltro = TBNombreSearch.Text.Trim();
                string apellidoFiltro = TBApellidoSearch.Text.Trim();
                string dniFiltro = TBDniSearch.Text.Trim();

                string query = @"SELECT
                                    id_cliente AS [ID],
                                    nombre_cliente AS [Nombre],
                                    apellido_cliente AS [Apellido],
                                    dni_cliente AS [DNI],
                                    domicilio_cliente AS [Domicilio],
                                    telefono_cliente AS [Teléfono]
                                 FROM Cliente";

                List<string> condiciones = new();
                using var cmd = new SqlCommand();

                if (!string.IsNullOrEmpty(nombreFiltro))
                {
                    condiciones.Add("nombre_cliente LIKE @Nombre");
                    cmd.Parameters.AddWithValue("@Nombre", "%" + nombreFiltro + "%");
                }
                if (!string.IsNullOrEmpty(apellidoFiltro))
                {
                    condiciones.Add("apellido_cliente LIKE @Apellido");
                    cmd.Parameters.AddWithValue("@Apellido", "%" + apellidoFiltro + "%");
                }
                if (!string.IsNullOrEmpty(dniFiltro))
                {
                    condiciones.Add("CAST(dni_cliente AS VARCHAR) LIKE @Dni");
                    cmd.Parameters.AddWithValue("@Dni", "%" + dniFiltro + "%");
                }

                if (condiciones.Count > 0)
                    query += " WHERE " + string.Join(" AND ", condiciones);

                query += " ORDER BY id_cliente DESC";
                cmd.CommandText = query;

                using var conn = new SqlConnection(connectionString);
                cmd.Connection = conn;
                var adapter = new SqlDataAdapter(cmd);
                var dt = new DataTable();
                adapter.Fill(dt);
                dgvClientes.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al buscar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BLimpiar_Click(object sender, EventArgs e)
        {
            TBNombreSearch.Clear();
            TBApellidoSearch.Clear();
            TBDniSearch.Clear();
            CargarDatos();
            if (string.IsNullOrEmpty(accionActual))
                LimpiarCampos();
        }

        private void SoloLetras_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
                e.Handled = true;
        }

        private void SoloNumeros_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                e.Handled = true;
        }
    }
}
