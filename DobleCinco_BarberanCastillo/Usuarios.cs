using DobleCinco_BarberanCastillo.Controles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DobleCinco_BarberanCastillo
{

    public partial class Usuarios : Form
    {
        string connectionString = ConfigurationManager.ConnectionStrings["doble_cinco"].ConnectionString;
        int idSeleccionado = 0;
        private static Usuarios instancia = null;
        int estadoFiltro = 0;
        public static Usuarios VentanaUnica()
        {
            if (instancia == null || instancia.IsDisposed)
            {
                instancia = new Usuarios();
                return instancia;
            }
            return instancia;
        }
        public Usuarios()
        {
            InitializeComponent();            Tema.Aplicar(this);
            // Solo estetica: el combo de perfil ocupa todo el ancho y usa la misma fuente que los campos
            foreach (Control c in cuPerfil2.Controls)
            {
                c.Dock = DockStyle.Fill;
                c.Font = TNombre.Font;
            }
        }

        private void Usuarios_Load(object sender, EventArgs e)
        {
            CargarDatos();
            EstadoInicial();
        }

        private void EstadoInicial()
        {
            HabilitarCampos(false);
            BAgregar.Enabled = true;
            BModificar.Enabled = idSeleccionado > 0;
            BEliminar.Enabled = idSeleccionado > 0;
            BAceptar.Enabled = false;
            BCancelar.Enabled = false;
        }

        private void EstadoAccion(bool editaCampos)
        {
            HabilitarCampos(editaCampos);
            BAgregar.Enabled = false;
            BModificar.Enabled = false;
            BEliminar.Enabled = false;
            BAceptar.Enabled = true;
            BCancelar.Enabled = true;
        }

        private void HabilitarCampos(bool habilitar)
        {
            TNombre.Enabled = habilitar;
            TApellido.Enabled = habilitar;
            TCorreo.Enabled = habilitar;
            TTelefono.Enabled = habilitar;
            TContraseña.Enabled = habilitar;
            TDni.Enabled = habilitar;
            TDireccion.Enabled = habilitar;
            cuPerfil2.Enabled = habilitar;
            DTNacimiento.Enabled = habilitar;
        }

        private void Finalizar()
        {
            LimpiarCampos();
            accionActual = "";
            EstadoInicial();
            CargarDatos();
        }

        private bool ValidarCamposObligatorios()
        {
            if (string.IsNullOrWhiteSpace(TNombre.Text) ||
                string.IsNullOrWhiteSpace(TApellido.Text) ||
                string.IsNullOrWhiteSpace(TDni.Text) ||
                string.IsNullOrWhiteSpace(TCorreo.Text) ||
                string.IsNullOrWhiteSpace(TContraseña.Text) ||
                string.IsNullOrWhiteSpace(TTelefono.Text) ||
                string.IsNullOrWhiteSpace(TDireccion.Text) ||
                cuPerfil2.IdSeleccionado <= 0)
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

            string correo = TCorreo.Text.Trim();
            string patronCorreo = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(correo, patronCorreo))
            {
                MessageBox.Show("Ingrese un correo electrónico válido (ejemplo: usuario@dominio.com)",
                                "Formato inválido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                TCorreo.Focus();
                return false;
            }

            return true;
        }

        private void CargarDatos()
        {
            using var conn = new SqlConnection(connectionString);
            // Selecciona solo las columnas que quieres mostrar y les pones alias para los headers
            string query = @"SELECT 
                        u.id_usuario AS [ID], 
                        u.nombre_usuario AS [Nombre], 
                        u.apellido_usuario AS [Apellido], 
                        u.correo_usuario AS [Correo], 
                        u.telefono_usuario AS [Teléfono],
                        u.contraseña_usuario AS [Contraseña],
                        u.dni_usuario AS [DNI],
                        u.direccion_usuario AS [Dirección],
                        u.id_perfil AS [IdPerfil],           -- Agrega el ID del perfil
                        p.perfil_descripcion AS [Perfil],    -- Mantén la descripción para mostrar
                        u.id_estado AS [Estado]
                     FROM Usuario u
                     INNER JOIN perfil p ON u.id_perfil = p.id_perfil";

            var da = new SqlDataAdapter(query, conn);
            var dt = new DataTable();
            da.Fill(dt);
            dgvUsuarios.DataSource = null;
            dgvUsuarios.DataSource = dt;
            dgvUsuarios.Refresh();

            // Oculta la columna id_estado
            if (dgvUsuarios.Columns.Contains("Estado"))
                dgvUsuarios.Columns["Estado"].Visible = false;

            if (dgvUsuarios.Columns.Contains("IdPerfil"))
                dgvUsuarios.Columns["IdPerfil"].Visible = false;

            dgvUsuarios.ClearSelection();
        }

        private void BAgregar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            dgvUsuarios.ClearSelection();
            accionActual = "agregar";
            EstadoAccion(true);
            TNombre.Focus();
        }

        private bool AgregarUsuario()
        {
            if (!ValidarCamposObligatorios()) return false;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    // 1. Verificar si el DNI o el correo ya existen
                    string checkQuery = "SELECT COUNT(*) FROM Usuario WHERE dni_usuario = @Dni OR correo_usuario = @Correo";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@Dni", TDni.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Correo", TCorreo.Text.Trim());

                    conn.Open();
                    int count = (int)checkCmd.ExecuteScalar();
                    conn.Close();

                    if (count > 0)
                    {
                        string checkDni = "SELECT COUNT(*) FROM Usuario WHERE dni_usuario = @Dni";
                        string checkCorreo = "SELECT COUNT(*) FROM Usuario WHERE correo_usuario = @Correo";
                        SqlCommand cmdDni = new SqlCommand(checkDni, conn);
                        SqlCommand cmdCorreo = new SqlCommand(checkCorreo, conn);
                        cmdDni.Parameters.AddWithValue("@Dni", TDni.Text.Trim());
                        cmdCorreo.Parameters.AddWithValue("@Correo", TCorreo.Text.Trim());

                        conn.Open();
                        int dniDuplicado = (int)cmdDni.ExecuteScalar();
                        int correoDuplicado = (int)cmdCorreo.ExecuteScalar();
                        conn.Close();

                        if (dniDuplicado > 0 && correoDuplicado > 0)
                        {
                            MessageBox.Show("El DNI y el correo ingresados ya están registrados. Por favor, ingresa datos diferentes.", "Datos duplicados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            TDni.Focus();
                        }
                        else if (dniDuplicado > 0)
                        {
                            MessageBox.Show("El DNI ingresado ya está registrado. Por favor, ingresa uno diferente.", "DNI duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            TDni.Focus();
                        }
                        else
                        {
                            MessageBox.Show("El correo ingresado ya está registrado. Por favor, ingresa uno diferente.", "Correo duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            TCorreo.Focus();
                        }

                        return false;
                    }

                    // 2. Insertar el usuario si no hay duplicados
                    string query = "INSERT INTO Usuario (nombre_usuario, apellido_usuario, correo_usuario, telefono_usuario, dni_usuario, contraseña_usuario, direccion_usuario, id_perfil, id_estado, fecha_nacimiento_usuario) VALUES (@Nombre, @Apellido, @Correo, @Telefono, @Dni, @Contraseña, @Direccion, @Perfil, 1, @Fecha)";
                    SqlCommand cmdInsert = new SqlCommand(query, conn);
                    cmdInsert.Parameters.AddWithValue("@Nombre", TNombre.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@Apellido", TApellido.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@Correo", TCorreo.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@Telefono", TTelefono.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@Dni", TDni.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@Contraseña", TContraseña.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@Direccion", TDireccion.Text.Trim());
                    cmdInsert.Parameters.AddWithValue("@Fecha", DTNacimiento.Value);
                    cmdInsert.Parameters.AddWithValue("@Perfil", cuPerfil2.IdSeleccionado);
                    conn.Open();
                    cmdInsert.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Usuario agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al agregar usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        private bool ModificarUsuario()
        {
            if (!ValidarCamposObligatorios()) return false;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    string checkQuery = "SELECT COUNT(*) FROM Usuario WHERE (dni_usuario = @Dni OR correo_usuario = @Correo) AND id_usuario != @IdUsuario";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@Dni", TDni.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Correo", TCorreo.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@IdUsuario", idSeleccionado);

                    conn.Open();
                    int count = (int)checkCmd.ExecuteScalar();
                    conn.Close();

                    if (count > 0)
                    {
                        string checkDni = "SELECT COUNT(*) FROM Usuario WHERE dni_usuario = @Dni AND id_usuario != @IdUsuario";
                        string checkCorreo = "SELECT COUNT(*) FROM Usuario WHERE correo_usuario = @Correo AND id_usuario != @IdUsuario";
                        SqlCommand cmdDni = new SqlCommand(checkDni, conn);
                        SqlCommand cmdCorreo = new SqlCommand(checkCorreo, conn);
                        cmdDni.Parameters.AddWithValue("@Dni", TDni.Text.Trim());
                        cmdCorreo.Parameters.AddWithValue("@Correo", TCorreo.Text.Trim());
                        cmdDni.Parameters.AddWithValue("@IdUsuario", idSeleccionado);
                        cmdCorreo.Parameters.AddWithValue("@IdUsuario", idSeleccionado);

                        conn.Open();
                        int dniDuplicado = (int)cmdDni.ExecuteScalar();
                        int correoDuplicado = (int)cmdCorreo.ExecuteScalar();
                        conn.Close();

                        if (dniDuplicado > 0 && correoDuplicado > 0)
                        {
                            MessageBox.Show("El DNI y el correo ingresados ya están registrados. Por favor, ingresa datos diferentes.", "Datos duplicados", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            TDni.Focus();
                        }
                        else if (dniDuplicado > 0)
                        {
                            MessageBox.Show("El DNI ingresado ya está registrado. Por favor, ingresa uno diferente.", "DNI duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            TDni.Focus();
                        }
                        else
                        {
                            MessageBox.Show("El correo ingresado ya está registrado. Por favor, ingresa uno diferente.", "Correo duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            TCorreo.Focus();
                        }
                        return false;
                    }

                    string query = "UPDATE Usuario SET nombre_usuario=@Nombre, apellido_usuario=@Apellido, correo_usuario=@Correo, telefono_usuario=@Telefono, dni_usuario=@Dni, contraseña_usuario=@Contraseña, direccion_usuario=@Direccion, fecha_nacimiento_usuario=@Fecha, id_perfil=@Perfil WHERE id_usuario=@Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Nombre", TNombre.Text.Trim());
                    cmd.Parameters.AddWithValue("@Apellido", TApellido.Text.Trim());
                    cmd.Parameters.AddWithValue("@Correo", TCorreo.Text.Trim());
                    cmd.Parameters.AddWithValue("@Telefono", TTelefono.Text.Trim());
                    cmd.Parameters.AddWithValue("@Dni", TDni.Text.Trim());
                    cmd.Parameters.AddWithValue("@Contraseña", TContraseña.Text.Trim());
                    cmd.Parameters.AddWithValue("@Direccion", TDireccion.Text.Trim());
                    cmd.Parameters.AddWithValue("@Fecha", DTNacimiento.Value);
                    cmd.Parameters.AddWithValue("@Perfil", cuPerfil2.IdSeleccionado);
                    cmd.Parameters.AddWithValue("@Id", idSeleccionado);

                    conn.Open();
                    cmd.ExecuteNonQuery();
                    conn.Close();

                    MessageBox.Show("Usuario modificado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al modificar usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        private bool EliminarUsuario()
        {
            try
            {
                int estadoUsuario = -1;
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT id_estado FROM Usuario WHERE id_usuario=@Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Id", idSeleccionado);
                    conn.Open();
                    var result = cmd.ExecuteScalar();
                    if (result == null)
                    {
                        MessageBox.Show("El usuario ya no existe.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return true;
                    }
                    if (int.TryParse(result.ToString(), out int estado))
                    {
                        estadoUsuario = estado;
                    }
                }

                int nuevoEstado = (estadoUsuario == 1) ? 0 : 1;
                string accion = nuevoEstado == 0 ? "baja" : "alta";

                var confirmar = MessageBox.Show($"¿Dar de {accion} al usuario \"{TNombre.Text} {TApellido.Text}\"?",
                    "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (confirmar != DialogResult.Yes) return false;

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Usuario SET id_estado=@NuevoEstado WHERE id_usuario=@Id";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@NuevoEstado", nuevoEstado);
                    cmd.Parameters.AddWithValue("@Id", idSeleccionado);
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }

                return true;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cambiar el estado del usuario: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }


        private void BModificar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un usuario de la grilla para modificar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            accionActual = "modificar";
            EstadoAccion(true);
            TNombre.Focus();
        }

        private void BEliminar_Click(object sender, EventArgs e)
        {
            if (idSeleccionado == 0)
            {
                MessageBox.Show("Seleccione un usuario de la grilla.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            accionActual = "eliminar";
            EstadoAccion(false); // los campos quedan bloqueados, solo se confirma
        }


        private void LimpiarCampos()
        {
            TNombre.Clear();
            TApellido.Clear();
            TCorreo.Clear();
            TTelefono.Clear();
            TDni.Clear();
            TContraseña.Clear();
            TDireccion.Clear();
            idSeleccionado = 0;
        }

        private void TDni_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Cancela el evento, evitando que el carácter se ingrese
            }
        }

        private void TNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true; // Cancela el evento, evitando que el carácter se ingrese
            }
        }

        private void TApellido_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && e.KeyChar != ' ')
            {
                e.Handled = true; // Cancela el evento, evitando que el carácter se ingrese
            }
        }

        private void TCorreo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsDigit(e.KeyChar) &&
                e.KeyChar != '@' && e.KeyChar != '.' && e.KeyChar != '_' && e.KeyChar != '-')
            {
                e.Handled = true; // Cancela el evento, evitando que el carácter se ingrese
            }
        }

        private void TTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true; // Cancela el evento, evitando que el carácter se ingrese
            }
        }

        private void TNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cuPerfil2_Load(object sender, EventArgs e)
        {

        }

        private void dgvUsuarios_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            // Mientras hay una acción en curso no se cambia el usuario elegido
            if (e.RowIndex < 0 || accionActual != "") return;

            DataGridViewRow fila = dgvUsuarios.Rows[e.RowIndex];
            idSeleccionado = Convert.ToInt32(fila.Cells["Id"].Value);
            TNombre.Text = fila.Cells["Nombre"].Value.ToString();
            TApellido.Text = fila.Cells["Apellido"].Value.ToString();
            TCorreo.Text = fila.Cells["Correo"].Value.ToString();
            TTelefono.Text = fila.Cells["Teléfono"].Value.ToString();
            TContraseña.Text = fila.Cells["Contraseña"].Value.ToString();
            TDni.Text = fila.Cells["DNI"].Value.ToString();
            TDireccion.Text = fila.Cells["Dirección"].Value.ToString();
            cuPerfil2.IdSeleccionado = Convert.ToInt32(fila.Cells["IdPerfil"].Value);
            BModificar.Enabled = true;
            BEliminar.Enabled = true;
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void BAceptar_Click(object sender, EventArgs e)
        {
            bool ok;
            switch (accionActual)
            {
                case "agregar":
                    ok = AgregarUsuario();
                    break;
                case "modificar":
                    ok = ModificarUsuario();
                    break;
                case "eliminar":
                    ok = EliminarUsuario();
                    break;
                default:
                    MessageBox.Show("No se ha seleccionado ninguna acción.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
            }

            // Si falló una validación se queda editando para corregir
            if (ok) Finalizar();
        }
        private string accionActual = ""; // "agregar", "modificar", "eliminar"

        private void BCancelar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
            accionActual = "";
            dgvUsuarios.ClearSelection();
            EstadoInicial();
        }

        //FILTROS
        /*private void BBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombreFiltro = TBNombreSearch.Text.Trim();
                string dniFiltro = TBDniSearch.Text.Trim();
                int perfilFiltro = Convert.ToInt32(CBRolSearch.SelectedValue);
                int estadoFiltro = CBEstadoSearch.SelectedIndex; // 0: Todos, 1: Activo, 2: Inactivo

                // Llamar a CargarDatos con los filtros
                CargarDatos();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al buscar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        */
        private void BBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string nombreFiltro = TBNombreSearch.Text.Trim();
                string dniFiltro = TBDniSearch.Text.Trim();
                int perfilFiltro = CBRolSearch.SelectedIndex; // Asume que 0 es "Todos"
                int estadoFiltro = CBEstadoSearch.SelectedIndex; // 0: Todos, 1: Activo, 2: Inactivo

                string query = @"SELECT 
                u.id_usuario AS [ID], 
                u.nombre_usuario AS [Nombre], 
                u.apellido_usuario AS [Apellido], 
                u.correo_usuario AS [Correo], 
                u.telefono_usuario AS [Teléfono],
                u.contraseña_usuario AS [Contraseña],
                u.dni_usuario AS [DNI],
                u.direccion_usuario AS [Dirección],
                u.id_perfil AS [IdPerfil],
                p.perfil_descripcion AS [Perfil],
                u.id_estado AS [Estado]
                FROM Usuario u
                INNER JOIN perfil p ON u.id_perfil = p.id_perfil";

                List<string> condiciones = new();
                SqlCommand cmd = new SqlCommand();

                if (!string.IsNullOrEmpty(nombreFiltro))
                {
                    condiciones.Add("u.nombre_usuario LIKE @Nombre");
                    cmd.Parameters.AddWithValue("@Nombre", "%" + nombreFiltro + "%");
                }
                if (!string.IsNullOrEmpty(dniFiltro))
                {
                    condiciones.Add("u.dni_usuario LIKE @Dni");
                    cmd.Parameters.AddWithValue("@Dni", "%" + dniFiltro + "%");
                }
                if (perfilFiltro > 0) // 0 es "Todos"
                {
                    condiciones.Add("u.id_perfil = @Perfil");
                    cmd.Parameters.AddWithValue("@Perfil", perfilFiltro);
                }
                if (estadoFiltro > 0) // 0 es "Todos", 1: Activo, 2: Inactivo
                {
                    condiciones.Add("u.id_estado = @Estado");
                    cmd.Parameters.AddWithValue("@Estado", estadoFiltro == 1 ? 1 : 0);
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
                    dgvUsuarios.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ocurrió un error al buscar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            if (dgvUsuarios.Columns.Contains("Estado"))
                dgvUsuarios.Columns["Estado"].Visible = false;

            if (dgvUsuarios.Columns.Contains("IdPerfil"))
                dgvUsuarios.Columns["IdPerfil"].Visible = false;

            dgvUsuarios.ClearSelection();
            if (accionActual == "")
            {
                LimpiarCampos();
                EstadoInicial();
            }
        }

        // Evento para el botón "Limpiar Filtros"
        private void BLimpiar_Click(object sender, EventArgs e)
        {
            // Limpiar los controles de búsqueda
            TBNombreSearch.Clear();
            TBDniSearch.Clear();
            CBRolSearch.SelectedIndex = 0; // Vuelve a "[Todos los roles]"
            CBEstadoSearch.SelectedIndex = -1; // Vuelve a "[Todos los estados]"

            // Recargar la grilla con todos los datos
            CargarDatos();
            if (accionActual == "")
            {
                LimpiarCampos();
                EstadoInicial();
            }
        }

        private void TBDniSearch_Click(object sender, EventArgs e)
        {

        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvUsuarios_RowPrePaint(object sender, DataGridViewRowPrePaintEventArgs e)
        {
            var dgv = dgvUsuarios;
            if (dgv.Rows[e.RowIndex].Cells["Estado"].Value != null)
            {
                if (int.TryParse(dgv.Rows[e.RowIndex].Cells["Estado"].Value.ToString(), out int estado) && estado == 0)
                {
                    dgv.Rows[e.RowIndex].DefaultCellStyle.BackColor = Color.DarkRed;
                    dgv.Rows[e.RowIndex].DefaultCellStyle.ForeColor = Color.White;
                }
            }
        }
        }
    }
