namespace DobleCinco_BarberanCastillo
{
    partial class Clientes
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            LClientes = new Label();
            dgvClientes = new DataGridView();
            panel5 = new Panel();
            panel1 = new Panel();
            panelBusqueda = new Panel();
            panelDatos = new Panel();
            spacerBusq = new Panel();
            spacerDatos = new Panel();
            LDatos = new Label();
            BCancelar = new Button();
            BAceptar = new Button();
            BEliminar = new Button();
            BModificar = new Button();
            BAgregar = new Button();
            TTelefono = new TextBox();
            LTelefono = new Label();
            TDomicilio = new TextBox();
            LDomicilio = new Label();
            TDni = new TextBox();
            LDNI = new Label();
            TApellido = new TextBox();
            LApellido = new Label();
            TNombre = new TextBox();
            LNombre = new Label();
            BLimpiar = new Button();
            BBuscar = new Button();
            label3 = new Label();
            TBApellidoSearch = new TextBox();
            label2 = new Label();
            TBDniSearch = new TextBox();
            label1 = new Label();
            TBNombreSearch = new TextBox();
            LBusqueda = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            panel5.SuspendLayout();
            panel1.SuspendLayout();
            panelBusqueda.SuspendLayout();
            panelDatos.SuspendLayout();
            SuspendLayout();
            // 
            // panel5 (encabezado)
            // 
            panel5.BackColor = Color.FromArgb(22, 101, 52);
            panel5.Controls.Add(LClientes);
            panel5.Dock = DockStyle.Top;
            panel5.Name = "panel5";
            panel5.Size = new Size(1240, 70);
            panel5.TabIndex = 0;
            // 
            // LClientes
            // 
            LClientes.AutoSize = true;
            LClientes.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            LClientes.ForeColor = Color.White;
            LClientes.Location = new Point(24, 10);
            LClientes.Name = "LClientes";
            LClientes.Size = new Size(280, 41);
            LClientes.TabIndex = 0;
            LClientes.Text = "Gestión de Clientes";
            // 
            // panel1 (contenedor)
            // 
            panel1.BackColor = Color.FromArgb(237, 247, 240);
            panel1.Controls.Add(dgvClientes);
            panel1.Controls.Add(spacerDatos);
            panel1.Controls.Add(panelDatos);
            panel1.Controls.Add(spacerBusq);
            panel1.Controls.Add(panelBusqueda);
            panel1.Dock = DockStyle.Fill;
            panel1.Name = "panel1";
            panel1.Padding = new Padding(20);
            panel1.Size = new Size(1240, 740);
            panel1.TabIndex = 1;
            // 
            // panelBusqueda (tarjeta de filtros)
            // 
            panelBusqueda.BackColor = Color.White;
            panelBusqueda.BorderStyle = BorderStyle.FixedSingle;
            panelBusqueda.Controls.Add(LBusqueda);
            panelBusqueda.Controls.Add(label1);
            panelBusqueda.Controls.Add(TBNombreSearch);
            panelBusqueda.Controls.Add(label3);
            panelBusqueda.Controls.Add(TBApellidoSearch);
            panelBusqueda.Controls.Add(label2);
            panelBusqueda.Controls.Add(TBDniSearch);
            panelBusqueda.Controls.Add(BBuscar);
            panelBusqueda.Controls.Add(BLimpiar);
            panelBusqueda.Dock = DockStyle.Top;
            panelBusqueda.Name = "panelBusqueda";
            panelBusqueda.Size = new Size(1200, 110);
            panelBusqueda.TabIndex = 0;
            // 
            // spacerBusq
            // 
            spacerBusq.Dock = DockStyle.Top;
            spacerBusq.Name = "spacerBusq";
            spacerBusq.Size = new Size(1200, 16);
            spacerBusq.TabIndex = 1;
            // 
            // spacerDatos
            // 
            spacerDatos.Dock = DockStyle.Bottom;
            spacerDatos.Name = "spacerDatos";
            spacerDatos.Size = new Size(1200, 16);
            spacerDatos.TabIndex = 3;
            // 
            // panelDatos (tarjeta de datos del cliente)
            // 
            panelDatos.BackColor = Color.White;
            panelDatos.BorderStyle = BorderStyle.FixedSingle;
            panelDatos.Controls.Add(LDatos);
            panelDatos.Controls.Add(LNombre);
            panelDatos.Controls.Add(TNombre);
            panelDatos.Controls.Add(LApellido);
            panelDatos.Controls.Add(TApellido);
            panelDatos.Controls.Add(LDNI);
            panelDatos.Controls.Add(TDni);
            panelDatos.Controls.Add(LTelefono);
            panelDatos.Controls.Add(TTelefono);
            panelDatos.Controls.Add(LDomicilio);
            panelDatos.Controls.Add(TDomicilio);
            panelDatos.Controls.Add(BAceptar);
            panelDatos.Controls.Add(BCancelar);
            panelDatos.Controls.Add(BAgregar);
            panelDatos.Controls.Add(BModificar);
            panelDatos.Controls.Add(BEliminar);
            panelDatos.Dock = DockStyle.Bottom;
            panelDatos.Name = "panelDatos";
            panelDatos.Size = new Size(1200, 250);
            panelDatos.TabIndex = 2;
            // 
            // LBusqueda
            // 
            LBusqueda.AutoSize = true;
            LBusqueda.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            LBusqueda.ForeColor = Color.FromArgb(22, 101, 52);
            LBusqueda.Location = new Point(20, 10);
            LBusqueda.Name = "LBusqueda";
            LBusqueda.Size = new Size(93, 21);
            LBusqueda.TabIndex = 28;
            LBusqueda.Text = "Buscar por";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(20, 42);
            label1.Name = "label1";
            label1.Size = new Size(59, 19);
            label1.TabIndex = 30;
            label1.Text = "Nombre";
            // 
            // TBNombreSearch
            // 
            TBNombreSearch.Font = new Font("Segoe UI", 11F);
            TBNombreSearch.Location = new Point(22, 64);
            TBNombreSearch.Name = "TBNombreSearch";
            TBNombreSearch.Size = new Size(210, 27);
            TBNombreSearch.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(252, 42);
            label3.Name = "label3";
            label3.Size = new Size(60, 19);
            label3.TabIndex = 31;
            label3.Text = "Apellido";
            // 
            // TBApellidoSearch
            // 
            TBApellidoSearch.Font = new Font("Segoe UI", 11F);
            TBApellidoSearch.Location = new Point(254, 64);
            TBApellidoSearch.Name = "TBApellidoSearch";
            TBApellidoSearch.Size = new Size(210, 27);
            TBApellidoSearch.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(484, 42);
            label2.Name = "label2";
            label2.Size = new Size(33, 19);
            label2.TabIndex = 32;
            label2.Text = "DNI";
            // 
            // TBDniSearch
            // 
            TBDniSearch.Font = new Font("Segoe UI", 11F);
            TBDniSearch.Location = new Point(486, 64);
            TBDniSearch.Name = "TBDniSearch";
            TBDniSearch.Size = new Size(170, 27);
            TBDniSearch.TabIndex = 3;
            TBDniSearch.KeyPress += SoloNumeros_KeyPress;
            // 
            // BBuscar
            // 
            BBuscar.BackColor = Color.FromArgb(22, 101, 52);
            BBuscar.Cursor = Cursors.Hand;
            BBuscar.FlatAppearance.BorderSize = 0;
            BBuscar.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BBuscar.FlatStyle = FlatStyle.Flat;
            BBuscar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BBuscar.ForeColor = Color.White;
            BBuscar.Location = new Point(684, 62);
            BBuscar.Name = "BBuscar";
            BBuscar.Size = new Size(120, 32);
            BBuscar.TabIndex = 4;
            BBuscar.Text = "Buscar";
            BBuscar.UseVisualStyleBackColor = false;
            BBuscar.Click += BBuscar_Click;
            // 
            // BLimpiar
            // 
            BLimpiar.BackColor = Color.White;
            BLimpiar.Cursor = Cursors.Hand;
            BLimpiar.FlatAppearance.BorderColor = Color.FromArgb(22, 101, 52);
            BLimpiar.FlatAppearance.BorderSize = 1;
            BLimpiar.FlatStyle = FlatStyle.Flat;
            BLimpiar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BLimpiar.ForeColor = Color.FromArgb(22, 101, 52);
            BLimpiar.Location = new Point(816, 62);
            BLimpiar.Name = "BLimpiar";
            BLimpiar.Size = new Size(140, 32);
            BLimpiar.TabIndex = 5;
            BLimpiar.Text = "Limpiar filtros";
            BLimpiar.UseVisualStyleBackColor = false;
            BLimpiar.Click += BLimpiar_Click;
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.AllowUserToResizeRows = false;
            dgvClientes.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.BorderStyle = BorderStyle.FixedSingle;
            dgvClientes.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(22, 101, 52);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(22, 101, 52);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvClientes.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvClientes.ColumnHeadersHeight = 36;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(187, 230, 200);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvClientes.DefaultCellStyle = dataGridViewCellStyle2;
            dgvClientes.Dock = DockStyle.Fill;
            dgvClientes.EnableHeadersVisualStyles = false;
            dgvClientes.GridColor = Color.FromArgb(214, 237, 222);
            dgvClientes.MultiSelect = false;
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(187, 230, 200);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dgvClientes.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvClientes.RowTemplate.Height = 30;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(1200, 300);
            dgvClientes.TabIndex = 8;
            dgvClientes.CellClick += dgvClientes_CellClick;
            // 
            // LDatos
            // 
            LDatos.AutoSize = true;
            LDatos.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            LDatos.ForeColor = Color.FromArgb(22, 101, 52);
            LDatos.Location = new Point(20, 12);
            LDatos.Name = "LDatos";
            LDatos.Size = new Size(140, 21);
            LDatos.TabIndex = 63;
            LDatos.Text = "Datos del cliente";
            // 
            // LNombre
            // 
            LNombre.AutoSize = true;
            LNombre.Font = new Font("Segoe UI", 10F);
            LNombre.ForeColor = Color.Black;
            LNombre.Location = new Point(20, 46);
            LNombre.Name = "LNombre";
            LNombre.Size = new Size(59, 19);
            LNombre.TabIndex = 38;
            LNombre.Text = "Nombre";
            // 
            // TNombre
            // 
            TNombre.Enabled = false;
            TNombre.Font = new Font("Segoe UI", 11F);
            TNombre.Location = new Point(22, 68);
            TNombre.Name = "TNombre";
            TNombre.Size = new Size(270, 27);
            TNombre.TabIndex = 9;
            TNombre.KeyPress += SoloLetras_KeyPress;
            // 
            // LApellido
            // 
            LApellido.AutoSize = true;
            LApellido.Font = new Font("Segoe UI", 10F);
            LApellido.ForeColor = Color.Black;
            LApellido.Location = new Point(20, 108);
            LApellido.Name = "LApellido";
            LApellido.Size = new Size(60, 19);
            LApellido.TabIndex = 40;
            LApellido.Text = "Apellido";
            // 
            // TApellido
            // 
            TApellido.Enabled = false;
            TApellido.Font = new Font("Segoe UI", 11F);
            TApellido.Location = new Point(22, 130);
            TApellido.Name = "TApellido";
            TApellido.Size = new Size(270, 27);
            TApellido.TabIndex = 10;
            TApellido.KeyPress += SoloLetras_KeyPress;
            // 
            // LDNI
            // 
            LDNI.AutoSize = true;
            LDNI.Font = new Font("Segoe UI", 10F);
            LDNI.ForeColor = Color.Black;
            LDNI.Location = new Point(322, 46);
            LDNI.Name = "LDNI";
            LDNI.Size = new Size(33, 19);
            LDNI.TabIndex = 42;
            LDNI.Text = "DNI";
            // 
            // TDni
            // 
            TDni.Enabled = false;
            TDni.Font = new Font("Segoe UI", 11F);
            TDni.Location = new Point(324, 68);
            TDni.Name = "TDni";
            TDni.Size = new Size(270, 27);
            TDni.TabIndex = 11;
            TDni.KeyPress += SoloNumeros_KeyPress;
            // 
            // LTelefono
            // 
            LTelefono.AutoSize = true;
            LTelefono.Font = new Font("Segoe UI", 10F);
            LTelefono.ForeColor = Color.Black;
            LTelefono.Location = new Point(322, 108);
            LTelefono.Name = "LTelefono";
            LTelefono.Size = new Size(62, 19);
            LTelefono.TabIndex = 48;
            LTelefono.Text = "Teléfono";
            // 
            // TTelefono
            // 
            TTelefono.Enabled = false;
            TTelefono.Font = new Font("Segoe UI", 11F);
            TTelefono.Location = new Point(324, 130);
            TTelefono.Name = "TTelefono";
            TTelefono.Size = new Size(270, 27);
            TTelefono.TabIndex = 12;
            TTelefono.KeyPress += SoloNumeros_KeyPress;
            // 
            // LDomicilio
            // 
            LDomicilio.AutoSize = true;
            LDomicilio.Font = new Font("Segoe UI", 10F);
            LDomicilio.ForeColor = Color.Black;
            LDomicilio.Location = new Point(626, 46);
            LDomicilio.Name = "LDomicilio";
            LDomicilio.Size = new Size(68, 19);
            LDomicilio.TabIndex = 50;
            LDomicilio.Text = "Domicilio";
            // 
            // TDomicilio
            // 
            TDomicilio.Enabled = false;
            TDomicilio.Font = new Font("Segoe UI", 11F);
            TDomicilio.Location = new Point(628, 68);
            TDomicilio.Name = "TDomicilio";
            TDomicilio.Size = new Size(300, 27);
            TDomicilio.TabIndex = 13;
            // 
            // BAceptar
            // 
            BAceptar.BackColor = Color.FromArgb(22, 101, 52);
            BAceptar.Cursor = Cursors.Hand;
            BAceptar.Enabled = false;
            BAceptar.FlatAppearance.BorderSize = 0;
            BAceptar.FlatStyle = FlatStyle.Flat;
            BAceptar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BAceptar.ForeColor = Color.White;
            BAceptar.Location = new Point(22, 192);
            BAceptar.Name = "BAceptar";
            BAceptar.Size = new Size(150, 40);
            BAceptar.TabIndex = 14;
            BAceptar.Text = "Aceptar";
            BAceptar.UseVisualStyleBackColor = false;
            BAceptar.Click += BAceptar_Click;
            // 
            // BCancelar
            // 
            BCancelar.BackColor = Color.White;
            BCancelar.Cursor = Cursors.Hand;
            BCancelar.Enabled = false;
            BCancelar.FlatAppearance.BorderColor = Color.FromArgb(22, 101, 52);
            BCancelar.FlatAppearance.BorderSize = 1;
            BCancelar.FlatStyle = FlatStyle.Flat;
            BCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BCancelar.ForeColor = Color.FromArgb(22, 101, 52);
            BCancelar.Location = new Point(184, 192);
            BCancelar.Name = "BCancelar";
            BCancelar.Size = new Size(150, 40);
            BCancelar.TabIndex = 15;
            BCancelar.Text = "Cancelar";
            BCancelar.UseVisualStyleBackColor = false;
            BCancelar.Click += BCancelar_Click;
            // 
            // BAgregar
            // 
            BAgregar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BAgregar.BackColor = Color.FromArgb(22, 101, 52);
            BAgregar.Cursor = Cursors.Hand;
            BAgregar.FlatAppearance.BorderSize = 0;
            BAgregar.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BAgregar.FlatStyle = FlatStyle.Flat;
            BAgregar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BAgregar.ForeColor = Color.White;
            BAgregar.Location = new Point(990, 46);
            BAgregar.Name = "BAgregar";
            BAgregar.Size = new Size(186, 40);
            BAgregar.TabIndex = 16;
            BAgregar.Text = "Agregar cliente";
            BAgregar.UseVisualStyleBackColor = false;
            BAgregar.Click += BAgregar_Click;
            // 
            // BModificar
            // 
            BModificar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BModificar.BackColor = Color.FromArgb(22, 101, 52);
            BModificar.Cursor = Cursors.Hand;
            BModificar.FlatAppearance.BorderSize = 0;
            BModificar.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BModificar.FlatStyle = FlatStyle.Flat;
            BModificar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BModificar.ForeColor = Color.White;
            BModificar.Location = new Point(990, 96);
            BModificar.Name = "BModificar";
            BModificar.Size = new Size(186, 40);
            BModificar.TabIndex = 17;
            BModificar.Text = "Modificar";
            BModificar.UseVisualStyleBackColor = false;
            BModificar.Click += BModificar_Click;
            // 
            // BEliminar
            // 
            BEliminar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BEliminar.BackColor = Color.White;
            BEliminar.Cursor = Cursors.Hand;
            BEliminar.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
            BEliminar.FlatAppearance.BorderSize = 1;
            BEliminar.FlatAppearance.MouseOverBackColor = Color.FromArgb(254, 242, 242);
            BEliminar.FlatStyle = FlatStyle.Flat;
            BEliminar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BEliminar.ForeColor = Color.FromArgb(185, 28, 28);
            BEliminar.Location = new Point(990, 146);
            BEliminar.Name = "BEliminar";
            BEliminar.Size = new Size(186, 40);
            BEliminar.TabIndex = 18;
            BEliminar.Text = "Eliminar";
            BEliminar.UseVisualStyleBackColor = false;
            BEliminar.Click += BEliminar_Click;
            // 
            // Clientes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 247, 240);
            ClientSize = new Size(1240, 810);
            Controls.Add(panel1);
            Controls.Add(panel5);
            ForeColor = Color.FromArgb(31, 41, 55);
            MinimumSize = new Size(1000, 720);
            Name = "Clientes";
            Text = "Clientes";
            Load += Clientes_Load;
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel1.ResumeLayout(false);
            panelBusqueda.ResumeLayout(false);
            panelBusqueda.PerformLayout();
            panelDatos.ResumeLayout(false);
            panelDatos.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label LClientes;
        private DataGridView dgvClientes;
        private Panel panel5;
        private Panel panel1;
        private Panel panelBusqueda;
        private Panel panelDatos;
        private Panel spacerBusq;
        private Panel spacerDatos;
        private Label LBusqueda;
        private TextBox TBNombreSearch;
        private Label label1;
        private TextBox TBApellidoSearch;
        private Label label3;
        private TextBox TBDniSearch;
        private Label label2;
        private Button BBuscar;
        private Button BLimpiar;
        private Label LDatos;
        private Label LNombre;
        private TextBox TNombre;
        private Label LApellido;
        private TextBox TApellido;
        private Label LDNI;
        private TextBox TDni;
        private Label LTelefono;
        private TextBox TTelefono;
        private Label LDomicilio;
        private TextBox TDomicilio;
        private Button BAceptar;
        private Button BCancelar;
        private Button BAgregar;
        private Button BModificar;
        private Button BEliminar;
    }
}