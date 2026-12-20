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
            EstadoInicial();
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
                dgvClientes.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar clientes: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void EstadoInicial()
        {
            HabilitarCampos(false);
            BAgregar.Enabled = true;
            BModificar.Enabled = idSeleccionado > 0;
            BAceptar.Enabled = false;
            BCancelar.Enabled = false;
        }

        private void EstadoAccion(bool editaCampos)
        {
            HabilitarCampos(editaCampos);
            BAgregar.Enabled = false;
            BModificar.Enabled = false;
            BAceptar.Enabled = true;
            BCancelar.Enabled = true;
        }

        private void HabilitarCampos(bool habilitar)
        {
            TNombre.Enabled = habilitar;
            TApellido.Enabled = habilitar;
            TDni.Enabled = habilitar;
            TDomicilio.Enabled = habilitar;
            TTelefono.Enabled = habilitar;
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

        private void Finalizar()
        {
            LimpiarCampos();
            accionActual = "";
            EstadoInicial();
            CargarDatos();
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

            if (!long.TryParse(TDni.Text.Trim(), out _))
            {
                MessageBox.Show("El DNI debe contener únicamente números.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TDni.Focus();
                return false;
            }

            if (!long.TryParse(TTelefono.Text.Trim(), out _))
            {
                MessageBox.Show("El teléfono debe contener únicamente números.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TTelefono.Focus();
                return false;
            }

            return true;
        }

        private void BAgregar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            dgvClientes.ClearSelection();
            accionActual = "agregar";
            EstadoAccion(true);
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
            EstadoAccion(true);
            TNombre.Focus();
        }

        private void BAceptar_Click(object sender, EventArgs e)
        {
            bool ok;
            switch (accionActual)
            {
                case "agregar":
                    ok = AgregarCliente();
                    break;
                case "modificar":
                    ok = ModificarCliente();
                    break;
                default:
                    MessageBox.Show("No se ha seleccionado ninguna acción.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            // Si falló una validación se queda editando para corregir
            if (ok) Finalizar();
        }

        private void BCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            accionActual = "";
            dgvClientes.ClearSelection();
            EstadoInicial();
        }

        private bool AgregarCliente()
        {
            if (!ValidarCampos()) return false;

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
                        return false;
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
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al agregar cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private bool ModificarCliente()
        {
            if (!ValidarCampos()) return false;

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
                        return false;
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
                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al modificar cliente: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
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
            BModificar.Enabled = true;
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
                dgvClientes.ClearSelection();
                if (string.IsNullOrEmpty(accionActual))
                {
                    LimpiarCampos();
                    EstadoInicial();
                }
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
            {
                LimpiarCampos();
                EstadoInicial();
            }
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
