namespace DobleCinco_BarberanCastillo
{
    partial class Usuarios
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            LUsuarios = new Label();
            dgvUsuarios = new DataGridView();
            panel5 = new Panel();
            panel1 = new Panel();
            LDatos = new Label();
            CBEstadoSearch = new ComboBox();
            LEstado = new Label();
            BCancelar = new Button();
            BAceptar = new Button();
            DTNacimiento = new DateTimePicker();
            LFechaNac = new Label();
            cuPerfil2 = new DobleCinco_BarberanCastillo.Controles.CUPerfil();
            LCategoria = new Label();
            BEliminar = new Button();
            BModificar = new Button();
            BAgregar = new Button();
            TDireccion = new TextBox();
            Direccion = new Label();
            TTelefono = new TextBox();
            LTelefono = new Label();
            TContraseña = new TextBox();
            LContraseña = new Label();
            TCorreo = new TextBox();
            LCorreo = new Label();
            TDni = new TextBox();
            LDNI = new Label();
            TApellido = new TextBox();
            LApellido = new Label();
            TNombre = new TextBox();
            LNombre = new Label();
            BLimpiar = new Button();
            BBuscar = new Button();
            CBRolSearch = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            TBDniSearch = new TextBox();
            label1 = new Label();
            TBNombreSearch = new TextBox();
            LBusqueda = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).BeginInit();
            panel5.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // LUsuarios
            // 
            LUsuarios.AutoSize = true;
            LUsuarios.Font = new Font("Segoe UI Semibold", 18F);
            LUsuarios.ForeColor = Color.White;
            LUsuarios.Location = new Point(22, 14);
            LUsuarios.Name = "LUsuarios";
            LUsuarios.Size = new Size(206, 37);
            LUsuarios.TabIndex = 0;
            LUsuarios.Text = "Gestión de Usuarios";
            // 
            // dgvUsuarios
            // 
            dgvUsuarios.AllowUserToAddRows = false;
            dgvUsuarios.AllowUserToDeleteRows = false;
            dgvUsuarios.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvUsuarios.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvUsuarios.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUsuarios.BackgroundColor = Color.White;
            dgvUsuarios.BorderStyle = BorderStyle.None;
            dgvUsuarios.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvUsuarios.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(20, 83, 45);
            dataGridViewCellStyle3.Font = new Font("Segoe UI Semibold", 10F);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(20, 83, 45);
            dataGridViewCellStyle3.SelectionForeColor = Color.White;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvUsuarios.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvUsuarios.ColumnHeadersHeight = 38;
            dgvUsuarios.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.White;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle1.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvUsuarios.DefaultCellStyle = dataGridViewCellStyle1;
            dgvUsuarios.EnableHeadersVisualStyles = false;
            dgvUsuarios.GridColor = Color.FromArgb(229, 231, 235);
            dgvUsuarios.Location = new Point(24, 120);
            dgvUsuarios.Name = "dgvUsuarios";
            dgvUsuarios.RowHeadersVisible = false;
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(31, 41, 55);
            dgvUsuarios.RowsDefaultCellStyle = dataGridViewCellStyle2;
            dgvUsuarios.RowTemplate.Height = 34;
            dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUsuarios.Size = new Size(1152, 262);
            dgvUsuarios.TabIndex = 8;
            dgvUsuarios.CellClick += dgvUsuarios_CellClick;
            dgvUsuarios.CellContentClick += dgvUsuarios_CellContentClick;
            dgvUsuarios.RowPrePaint += dgvUsuarios_RowPrePaint;
            // 
            // (estilo filas alternadas)
            // 
            dataGridViewCellStyle4.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(31, 41, 55);
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(20, 83, 45);
            panel5.Controls.Add(LUsuarios);
            panel5.Dock = DockStyle.Top;
            panel5.Location = new Point(20, 20);
            panel5.Name = "panel5";
            panel5.Size = new Size(1200, 66);
            panel5.TabIndex = 22;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(LDatos);
            panel1.Controls.Add(CBEstadoSearch);
            panel1.Controls.Add(LEstado);
            panel1.Controls.Add(BCancelar);
            panel1.Controls.Add(BAceptar);
            panel1.Controls.Add(DTNacimiento);
            panel1.Controls.Add(LFechaNac);
            panel1.Controls.Add(cuPerfil2);
            panel1.Controls.Add(LCategoria);
            panel1.Controls.Add(BEliminar);
            panel1.Controls.Add(BModificar);
            panel1.Controls.Add(BAgregar);
            panel1.Controls.Add(TDireccion);
            panel1.Controls.Add(Direccion);
            panel1.Controls.Add(TTelefono);
            panel1.Controls.Add(LTelefono);
            panel1.Controls.Add(TContraseña);
            panel1.Controls.Add(LContraseña);
            panel1.Controls.Add(TCorreo);
            panel1.Controls.Add(LCorreo);
            panel1.Controls.Add(TDni);
            panel1.Controls.Add(LDNI);
            panel1.Controls.Add(TApellido);
            panel1.Controls.Add(LApellido);
            panel1.Controls.Add(TNombre);
            panel1.Controls.Add(LNombre);
            panel1.Controls.Add(BLimpiar);
            panel1.Controls.Add(BBuscar);
            panel1.Controls.Add(CBRolSearch);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(TBDniSearch);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(TBNombreSearch);
            panel1.Controls.Add(LBusqueda);
            panel1.Controls.Add(dgvUsuarios);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(20, 86);
            panel1.Name = "panel1";
            panel1.Size = new Size(1200, 704);
            panel1.TabIndex = 23;
            panel1.Paint += panel1_Paint;
            // 
            // LBusqueda
            // 
            LBusqueda.AutoSize = true;
            LBusqueda.Font = new Font("Segoe UI Semibold", 12F);
            LBusqueda.ForeColor = Color.FromArgb(20, 83, 45);
            LBusqueda.Location = new Point(22, 16);
            LBusqueda.Name = "LBusqueda";
            LBusqueda.Size = new Size(93, 21);
            LBusqueda.TabIndex = 28;
            LBusqueda.Text = "Buscar por:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F);
            label1.ForeColor = Color.FromArgb(107, 114, 128);
            label1.Location = new Point(22, 50);
            label1.Name = "label1";
            label1.Size = new Size(59, 19);
            label1.TabIndex = 30;
            label1.Text = "Nombre";
            // 
            // TBNombreSearch
            // 
            TBNombreSearch.BackColor = Color.FromArgb(249, 250, 251);
            TBNombreSearch.BorderStyle = BorderStyle.FixedSingle;
            TBNombreSearch.Font = new Font("Segoe UI", 11F);
            TBNombreSearch.ForeColor = Color.FromArgb(31, 41, 55);
            TBNombreSearch.Location = new Point(24, 72);
            TBNombreSearch.Name = "TBNombreSearch";
            TBNombreSearch.Size = new Size(210, 27);
            TBNombreSearch.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F);
            label2.ForeColor = Color.FromArgb(107, 114, 128);
            label2.Location = new Point(252, 50);
            label2.Name = "label2";
            label2.Size = new Size(33, 19);
            label2.TabIndex = 32;
            label2.Text = "DNI";
            // 
            // TBDniSearch
            // 
            TBDniSearch.BackColor = Color.FromArgb(249, 250, 251);
            TBDniSearch.BorderStyle = BorderStyle.FixedSingle;
            TBDniSearch.Font = new Font("Segoe UI", 11F);
            TBDniSearch.ForeColor = Color.FromArgb(31, 41, 55);
            TBDniSearch.Location = new Point(254, 72);
            TBDniSearch.Name = "TBDniSearch";
            TBDniSearch.Size = new Size(160, 27);
            TBDniSearch.TabIndex = 2;
            TBDniSearch.Click += TBDniSearch_Click;
            TBDniSearch.KeyPress += TDni_KeyPress;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F);
            label3.ForeColor = Color.FromArgb(107, 114, 128);
            label3.Location = new Point(432, 50);
            label3.Name = "label3";
            label3.Size = new Size(29, 19);
            label3.TabIndex = 34;
            label3.Text = "Rol";
            // 
            // CBRolSearch
            // 
            CBRolSearch.BackColor = Color.FromArgb(249, 250, 251);
            CBRolSearch.FlatStyle = FlatStyle.Flat;
            CBRolSearch.Font = new Font("Segoe UI", 11F);
            CBRolSearch.ForeColor = Color.FromArgb(31, 41, 55);
            CBRolSearch.FormattingEnabled = true;
            CBRolSearch.Items.AddRange(new object[] { "Todos", "Gerente", "Administrador", "Vendedor" });
            CBRolSearch.Location = new Point(434, 72);
            CBRolSearch.Name = "CBRolSearch";
            CBRolSearch.Size = new Size(170, 28);
            CBRolSearch.TabIndex = 3;
            // 
            // LEstado
            // 
            LEstado.AutoSize = true;
            LEstado.Font = new Font("Segoe UI", 9.5F);
            LEstado.ForeColor = Color.FromArgb(107, 114, 128);
            LEstado.Location = new Point(622, 50);
            LEstado.Name = "LEstado";
            LEstado.Size = new Size(50, 19);
            LEstado.TabIndex = 61;
            LEstado.Text = "Estado";
            // 
            // CBEstadoSearch
            // 
            CBEstadoSearch.BackColor = Color.FromArgb(249, 250, 251);
            CBEstadoSearch.FlatStyle = FlatStyle.Flat;
            CBEstadoSearch.Font = new Font("Segoe UI", 11F);
            CBEstadoSearch.ForeColor = Color.FromArgb(31, 41, 55);
            CBEstadoSearch.FormattingEnabled = true;
            CBEstadoSearch.Items.AddRange(new object[] { "Todos", "Activo", "Inactivo" });
            CBEstadoSearch.Location = new Point(624, 72);
            CBEstadoSearch.Name = "CBEstadoSearch";
            CBEstadoSearch.Size = new Size(150, 28);
            CBEstadoSearch.TabIndex = 4;
            // 
            // BBuscar
            // 
            BBuscar.BackColor = Color.FromArgb(22, 163, 74);
            BBuscar.Cursor = Cursors.Hand;
            BBuscar.FlatAppearance.BorderSize = 0;
            BBuscar.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            BBuscar.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BBuscar.FlatStyle = FlatStyle.Flat;
            BBuscar.Font = new Font("Segoe UI Semibold", 10F);
            BBuscar.ForeColor = Color.White;
            BBuscar.Location = new Point(796, 70);
            BBuscar.Name = "BBuscar";
            BBuscar.Size = new Size(120, 32);
            BBuscar.TabIndex = 5;
            BBuscar.Text = "Buscar";
            BBuscar.UseVisualStyleBackColor = false;
            BBuscar.Click += BBuscar_Click;
            // 
            // BLimpiar
            // 
            BLimpiar.BackColor = Color.FromArgb(229, 231, 235);
            BLimpiar.Cursor = Cursors.Hand;
            BLimpiar.FlatAppearance.BorderSize = 0;
            BLimpiar.FlatAppearance.MouseDownBackColor = Color.FromArgb(209, 213, 219);
            BLimpiar.FlatAppearance.MouseOverBackColor = Color.FromArgb(209, 213, 219);
            BLimpiar.FlatStyle = FlatStyle.Flat;
            BLimpiar.Font = new Font("Segoe UI Semibold", 10F);
            BLimpiar.ForeColor = Color.FromArgb(31, 41, 55);
            BLimpiar.Location = new Point(926, 70);
            BLimpiar.Name = "BLimpiar";
            BLimpiar.Size = new Size(140, 32);
            BLimpiar.TabIndex = 6;
            BLimpiar.Text = "Limpiar filtros";
            BLimpiar.UseVisualStyleBackColor = false;
            BLimpiar.Click += BLimpiar_Click;
            // 
            // LDatos
            // 
            LDatos.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LDatos.AutoSize = true;
            LDatos.Font = new Font("Segoe UI Semibold", 12F);
            LDatos.ForeColor = Color.FromArgb(20, 83, 45);
            LDatos.Location = new Point(22, 398);
            LDatos.Name = "LDatos";
            LDatos.Size = new Size(140, 21);
            LDatos.TabIndex = 63;
            LDatos.Text = "Datos del usuario";
            // 
            // LNombre
            // 
            LNombre.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LNombre.AutoSize = true;
            LNombre.Font = new Font("Segoe UI", 9.5F);
            LNombre.ForeColor = Color.FromArgb(107, 114, 128);
            LNombre.Location = new Point(22, 432);
            LNombre.Name = "LNombre";
            LNombre.Size = new Size(59, 19);
            LNombre.TabIndex = 38;
            LNombre.Text = "Nombre";
            // 
            // TNombre
            // 
            TNombre.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TNombre.BackColor = Color.FromArgb(249, 250, 251);
            TNombre.BorderStyle = BorderStyle.FixedSingle;
            TNombre.Enabled = false;
            TNombre.Font = new Font("Segoe UI", 11F);
            TNombre.ForeColor = Color.FromArgb(31, 41, 55);
            TNombre.Location = new Point(24, 454);
            TNombre.Name = "TNombre";
            TNombre.Size = new Size(250, 27);
            TNombre.TabIndex = 9;
            // 
            // LApellido
            // 
            LApellido.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LApellido.AutoSize = true;
            LApellido.Font = new Font("Segoe UI", 9.5F);
            LApellido.ForeColor = Color.FromArgb(107, 114, 128);
            LApellido.Location = new Point(22, 496);
            LApellido.Name = "LApellido";
            LApellido.Size = new Size(60, 19);
            LApellido.TabIndex = 40;
            LApellido.Text = "Apellido";
            // 
            // TApellido
            // 
            TApellido.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TApellido.BackColor = Color.FromArgb(249, 250, 251);
            TApellido.BorderStyle = BorderStyle.FixedSingle;
            TApellido.Enabled = false;
            TApellido.Font = new Font("Segoe UI", 11F);
            TApellido.ForeColor = Color.FromArgb(31, 41, 55);
            TApellido.Location = new Point(24, 518);
            TApellido.Name = "TApellido";
            TApellido.Size = new Size(250, 27);
            TApellido.TabIndex = 10;
            // 
            // LDNI
            // 
            LDNI.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LDNI.AutoSize = true;
            LDNI.Font = new Font("Segoe UI", 9.5F);
            LDNI.ForeColor = Color.FromArgb(107, 114, 128);
            LDNI.Location = new Point(22, 560);
            LDNI.Name = "LDNI";
            LDNI.Size = new Size(33, 19);
            LDNI.TabIndex = 42;
            LDNI.Text = "DNI";
            // 
            // TDni
            // 
            TDni.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TDni.BackColor = Color.FromArgb(249, 250, 251);
            TDni.BorderStyle = BorderStyle.FixedSingle;
            TDni.Enabled = false;
            TDni.Font = new Font("Segoe UI", 11F);
            TDni.ForeColor = Color.FromArgb(31, 41, 55);
            TDni.Location = new Point(24, 582);
            TDni.Name = "TDni";
            TDni.Size = new Size(250, 27);
            TDni.TabIndex = 11;
            TDni.KeyPress += TDni_KeyPress;
            // 
            // LCorreo
            // 
            LCorreo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LCorreo.AutoSize = true;
            LCorreo.Font = new Font("Segoe UI", 9.5F);
            LCorreo.ForeColor = Color.FromArgb(107, 114, 128);
            LCorreo.Location = new Point(302, 432);
            LCorreo.Name = "LCorreo";
            LCorreo.Size = new Size(51, 19);
            LCorreo.TabIndex = 44;
            LCorreo.Text = "Correo";
            // 
            // TCorreo
            // 
            TCorreo.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TCorreo.BackColor = Color.FromArgb(249, 250, 251);
            TCorreo.BorderStyle = BorderStyle.FixedSingle;
            TCorreo.Enabled = false;
            TCorreo.Font = new Font("Segoe UI", 11F);
            TCorreo.ForeColor = Color.FromArgb(31, 41, 55);
            TCorreo.Location = new Point(304, 454);
            TCorreo.Name = "TCorreo";
            TCorreo.Size = new Size(250, 27);
            TCorreo.TabIndex = 12;
            // 
            // LContraseña
            // 
            LContraseña.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LContraseña.AutoSize = true;
            LContraseña.Font = new Font("Segoe UI", 9.5F);
            LContraseña.ForeColor = Color.FromArgb(107, 114, 128);
            LContraseña.Location = new Point(302, 496);
            LContraseña.Name = "LContraseña";
            LContraseña.Size = new Size(78, 19);
            LContraseña.TabIndex = 46;
            LContraseña.Text = "Contraseña";
            // 
            // TContraseña
            // 
            TContraseña.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TContraseña.BackColor = Color.FromArgb(249, 250, 251);
            TContraseña.BorderStyle = BorderStyle.FixedSingle;
            TContraseña.Enabled = false;
            TContraseña.Font = new Font("Segoe UI", 11F);
            TContraseña.ForeColor = Color.FromArgb(31, 41, 55);
            TContraseña.Location = new Point(304, 518);
            TContraseña.Name = "TContraseña";
            TContraseña.Size = new Size(250, 27);
            TContraseña.TabIndex = 13;
            // 
            // LTelefono
            // 
            LTelefono.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LTelefono.AutoSize = true;
            LTelefono.Font = new Font("Segoe UI", 9.5F);
            LTelefono.ForeColor = Color.FromArgb(107, 114, 128);
            LTelefono.Location = new Point(302, 560);
            LTelefono.Name = "LTelefono";
            LTelefono.Size = new Size(62, 19);
            LTelefono.TabIndex = 48;
            LTelefono.Text = "Teléfono";
            // 
            // TTelefono
            // 
            TTelefono.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TTelefono.BackColor = Color.FromArgb(249, 250, 251);
            TTelefono.BorderStyle = BorderStyle.FixedSingle;
            TTelefono.Enabled = false;
            TTelefono.Font = new Font("Segoe UI", 11F);
            TTelefono.ForeColor = Color.FromArgb(31, 41, 55);
            TTelefono.Location = new Point(304, 582);
            TTelefono.Name = "TTelefono";
            TTelefono.Size = new Size(250, 27);
            TTelefono.TabIndex = 14;
            TTelefono.KeyPress += TTelefono_KeyPress;
            // 
            // Direccion
            // 
            Direccion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            Direccion.AutoSize = true;
            Direccion.Font = new Font("Segoe UI", 9.5F);
            Direccion.ForeColor = Color.FromArgb(107, 114, 128);
            Direccion.Location = new Point(582, 432);
            Direccion.Name = "Direccion";
            Direccion.Size = new Size(67, 19);
            Direccion.TabIndex = 50;
            Direccion.Text = "Dirección";
            // 
            // TDireccion
            // 
            TDireccion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TDireccion.BackColor = Color.FromArgb(249, 250, 251);
            TDireccion.BorderStyle = BorderStyle.FixedSingle;
            TDireccion.Enabled = false;
            TDireccion.Font = new Font("Segoe UI", 11F);
            TDireccion.ForeColor = Color.FromArgb(31, 41, 55);
            TDireccion.Location = new Point(584, 454);
            TDireccion.Name = "TDireccion";
            TDireccion.Size = new Size(250, 27);
            TDireccion.TabIndex = 15;
            // 
            // LCategoria
            // 
            LCategoria.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LCategoria.AutoSize = true;
            LCategoria.Font = new Font("Segoe UI", 9.5F);
            LCategoria.ForeColor = Color.FromArgb(107, 114, 128);
            LCategoria.Location = new Point(582, 496);
            LCategoria.Name = "LCategoria";
            LCategoria.Size = new Size(69, 19);
            LCategoria.TabIndex = 55;
            LCategoria.Text = "Categoría";
            // 
            // cuPerfil2
            // 
            cuPerfil2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            cuPerfil2.BackColor = Color.Transparent;
            cuPerfil2.Enabled = false;
            cuPerfil2.Location = new Point(584, 518);
            cuPerfil2.Name = "cuPerfil2";
            cuPerfil2.Size = new Size(250, 28);
            cuPerfil2.TabIndex = 16;
            // 
            // LFechaNac
            // 
            LFechaNac.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LFechaNac.AutoSize = true;
            LFechaNac.Font = new Font("Segoe UI", 9.5F);
            LFechaNac.ForeColor = Color.FromArgb(107, 114, 128);
            LFechaNac.Location = new Point(582, 560);
            LFechaNac.Name = "LFechaNac";
            LFechaNac.Size = new Size(141, 19);
            LFechaNac.TabIndex = 57;
            LFechaNac.Text = "Fecha de nacimiento";
            // 
            // DTNacimiento
            // 
            DTNacimiento.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            DTNacimiento.CalendarMonthBackground = Color.White;
            DTNacimiento.Enabled = false;
            DTNacimiento.Font = new Font("Segoe UI", 11F);
            DTNacimiento.Format = DateTimePickerFormat.Short;
            DTNacimiento.Location = new Point(584, 582);
            DTNacimiento.Name = "DTNacimiento";
            DTNacimiento.Size = new Size(250, 27);
            DTNacimiento.TabIndex = 17;
            // 
            // BAceptar
            // 
            BAceptar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            BAceptar.BackColor = Color.FromArgb(22, 163, 74);
            BAceptar.Cursor = Cursors.Hand;
            BAceptar.FlatAppearance.BorderSize = 0;
            BAceptar.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            BAceptar.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BAceptar.FlatStyle = FlatStyle.Flat;
            BAceptar.Font = new Font("Segoe UI Semibold", 10.5F);
            BAceptar.ForeColor = Color.White;
            BAceptar.Location = new Point(24, 638);
            BAceptar.Name = "BAceptar";
            BAceptar.Size = new Size(150, 38);
            BAceptar.TabIndex = 18;
            BAceptar.Text = "Aceptar";
            BAceptar.UseVisualStyleBackColor = false;
            BAceptar.Click += BAceptar_Click;
            // 
            // BCancelar
            // 
            BCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            BCancelar.BackColor = Color.FromArgb(229, 231, 235);
            BCancelar.Cursor = Cursors.Hand;
            BCancelar.FlatAppearance.BorderSize = 0;
            BCancelar.FlatAppearance.MouseDownBackColor = Color.FromArgb(209, 213, 219);
            BCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(209, 213, 219);
            BCancelar.FlatStyle = FlatStyle.Flat;
            BCancelar.Font = new Font("Segoe UI Semibold", 10.5F);
            BCancelar.ForeColor = Color.FromArgb(31, 41, 55);
            BCancelar.Location = new Point(186, 638);
            BCancelar.Name = "BCancelar";
            BCancelar.Size = new Size(150, 38);
            BCancelar.TabIndex = 19;
            BCancelar.Text = "Cancelar";
            BCancelar.UseVisualStyleBackColor = false;
            BCancelar.Click += BCancelar_Click;
            // 
            // BAgregar
            // 
            BAgregar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BAgregar.BackColor = Color.FromArgb(22, 163, 74);
            BAgregar.Cursor = Cursors.Hand;
            BAgregar.FlatAppearance.BorderSize = 0;
            BAgregar.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            BAgregar.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BAgregar.FlatStyle = FlatStyle.Flat;
            BAgregar.Font = new Font("Segoe UI Semibold", 10.5F);
            BAgregar.ForeColor = Color.White;
            BAgregar.Location = new Point(990, 454);
            BAgregar.Name = "BAgregar";
            BAgregar.Size = new Size(186, 40);
            BAgregar.TabIndex = 20;
            BAgregar.Text = "Agregar Usuario";
            BAgregar.UseVisualStyleBackColor = false;
            BAgregar.Click += BAgregar_Click;
            // 
            // BModificar
            // 
            BModificar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BModificar.BackColor = Color.FromArgb(229, 231, 235);
            BModificar.Cursor = Cursors.Hand;
            BModificar.FlatAppearance.BorderSize = 0;
            BModificar.FlatAppearance.MouseDownBackColor = Color.FromArgb(209, 213, 219);
            BModificar.FlatAppearance.MouseOverBackColor = Color.FromArgb(209, 213, 219);
            BModificar.FlatStyle = FlatStyle.Flat;
            BModificar.Font = new Font("Segoe UI Semibold", 10.5F);
            BModificar.ForeColor = Color.FromArgb(31, 41, 55);
            BModificar.Location = new Point(990, 504);
            BModificar.Name = "BModificar";
            BModificar.Size = new Size(186, 40);
            BModificar.TabIndex = 21;
            BModificar.Text = "Modificar";
            BModificar.UseVisualStyleBackColor = false;
            BModificar.Click += BModificar_Click;
            // 
            // BEliminar
            // 
            BEliminar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BEliminar.BackColor = Color.FromArgb(220, 38, 38);
            BEliminar.Cursor = Cursors.Hand;
            BEliminar.FlatAppearance.BorderSize = 0;
            BEliminar.FlatAppearance.MouseDownBackColor = Color.FromArgb(185, 28, 28);
            BEliminar.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28);
            BEliminar.FlatStyle = FlatStyle.Flat;
            BEliminar.Font = new Font("Segoe UI Semibold", 10F);
            BEliminar.ForeColor = Color.White;
            BEliminar.Location = new Point(990, 554);
            BEliminar.Name = "BEliminar";
            BEliminar.Size = new Size(186, 40);
            BEliminar.TabIndex = 22;
            BEliminar.Text = "Dar de baja / Dar de alta";
            BEliminar.UseVisualStyleBackColor = false;
            BEliminar.Click += BEliminar_Click;
            // 
            // Usuarios
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1240, 810);
            Controls.Add(panel1);
            Controls.Add(panel5);
            ForeColor = Color.FromArgb(31, 41, 55);
            MinimumSize = new Size(1000, 760);
            Name = "Usuarios";
            Padding = new Padding(20);
            Text = "Usuarios";
            Load += Usuarios_Load;
            ((System.ComponentModel.ISupportInitialize)dgvUsuarios).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label LUsuarios;
        private Label LFecha;
        private DataGridView dgvUsuarios;
        private DateTimePicker DTFecha;
        private Panel panel5;
        private Panel panel1;
        private Controles.CUPerfil cuPerfil1;
        private Label LBusqueda;
        private TextBox TBNombreSearch;
        private Label label2;
        private TextBox TBDniSearch;
        private Label label1;
        private ComboBox CBRolSearch;
        private Label label3;
        private Button BBuscar;
        private Button BLimpiar;
        private DateTimePicker DTNacimiento;
        private Label LFechaNac;
        private Controles.CUPerfil cuPerfil2;
        private Label LCategoria;
        private Button BEliminar;
        private Button BModificar;
        private Button BAgregar;
        private TextBox TDireccion;
        private Label Direccion;
        private TextBox TTelefono;
        private Label LTelefono;
        private TextBox TContraseña;
        private Label LContraseña;
        private TextBox TCorreo;
        private Label LCorreo;
        private TextBox TDni;
        private Label LDNI;
        private TextBox TApellido;
        private Label LApellido;
        private TextBox TNombre;
        private Label LNombre;
        private Button BAceptar;
        private Button BCancelar;
        private ComboBox CBEstadoSearch;
        private Label LEstado;
        private Label LDatos;
    }
}