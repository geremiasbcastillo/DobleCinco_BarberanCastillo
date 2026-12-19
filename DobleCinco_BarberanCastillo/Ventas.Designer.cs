namespace DobleCinco_BarberanCastillo
{
    partial class Ventas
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
            LVentas = new Label();
            panel5 = new Panel();
            panel6 = new Panel();
            panelIzq = new Panel();
            spacerV = new Panel();
            spacer1 = new Panel();
            spacer2 = new Panel();
            panelPie = new Panel();
            panel3 = new Panel();
            CUFormaDePago = new DobleCinco_BarberanCastillo.Controles.CUFormaDePago();
            LForma = new Label();
            DTPFecha = new DateTimePicker();
            LFecha = new Label();
            panel2 = new Panel();
            LTelefono = new Label();
            TBTelefono = new TextBox();
            BCancelar = new Button();
            BAceptar = new Button();
            label11 = new Label();
            TBDniSearch = new TextBox();
            BBuscarCliente = new Button();
            button2 = new Button();
            label6 = new Label();
            TBDomicilio = new TextBox();
            label5 = new Label();
            TBDni = new TextBox();
            label4 = new Label();
            TBApellido = new TextBox();
            label3 = new Label();
            label2 = new Label();
            TBNombre = new TextBox();
            BVenta = new Button();
            dgvDetalleVenta = new DataGridView();
            id_producto = new DataGridViewTextBoxColumn();
            producto_descripcion = new DataGridViewTextBoxColumn();
            producto_cantidad = new DataGridViewTextBoxColumn();
            producto_precio = new DataGridViewTextBoxColumn();
            panel4 = new Panel();
            BBuscarProducto = new Button();
            TBDescripcion = new TextBox();
            LDesc = new Label();
            TBProducto = new TextBox();
            LProducto = new Label();
            panel5.SuspendLayout();
            panel6.SuspendLayout();
            panelIzq.SuspendLayout();
            panelPie.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVenta).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel5 (encabezado)
            // 
            panel5.BackColor = Color.FromArgb(22, 101, 52);
            panel5.Controls.Add(LVentas);
            panel5.Dock = DockStyle.Top;
            panel5.Name = "panel5";
            panel5.Size = new Size(1464, 70);
            panel5.TabIndex = 0;
            // 
            // LVentas
            // 
            LVentas.AutoSize = true;
            LVentas.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            LVentas.ForeColor = Color.White;
            LVentas.Location = new Point(24, 10);
            LVentas.Name = "LVentas";
            LVentas.Size = new Size(110, 41);
            LVentas.TabIndex = 0;
            LVentas.Text = "Ventas";
            // 
            // panel6 (contenedor)
            // 
            panel6.BackColor = Color.FromArgb(237, 247, 240);
            panel6.Controls.Add(panelIzq);
            panel6.Controls.Add(spacerV);
            panel6.Controls.Add(panel2);
            panel6.Dock = DockStyle.Fill;
            panel6.Name = "panel6";
            panel6.Padding = new Padding(20);
            panel6.Size = new Size(1464, 886);
            panel6.TabIndex = 1;
            // 
            // panelIzq (columna izquierda)
            // 
            panelIzq.BackColor = Color.Transparent;
            panelIzq.Controls.Add(dgvDetalleVenta);
            panelIzq.Controls.Add(panelPie);
            panelIzq.Controls.Add(spacer2);
            panelIzq.Controls.Add(panel4);
            panelIzq.Controls.Add(spacer1);
            panelIzq.Controls.Add(panel3);
            panelIzq.Dock = DockStyle.Fill;
            panelIzq.Name = "panelIzq";
            panelIzq.Size = new Size(884, 846);
            panelIzq.TabIndex = 0;
            // 
            // spacerV
            // 
            spacerV.Dock = DockStyle.Right;
            spacerV.Name = "spacerV";
            spacerV.Size = new Size(20, 846);
            spacerV.TabIndex = 1;
            // 
            // spacer1
            // 
            spacer1.Dock = DockStyle.Top;
            spacer1.Name = "spacer1";
            spacer1.Size = new Size(884, 16);
            spacer1.TabIndex = 1;
            // 
            // spacer2
            // 
            spacer2.Dock = DockStyle.Top;
            spacer2.Name = "spacer2";
            spacer2.Size = new Size(884, 16);
            spacer2.TabIndex = 3;
            // 
            // panel3 (fecha y forma de pago)
            // 
            panel3.BackColor = Color.White;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(CUFormaDePago);
            panel3.Controls.Add(LForma);
            panel3.Controls.Add(DTPFecha);
            panel3.Controls.Add(LFecha);
            panel3.Dock = DockStyle.Top;
            panel3.Name = "panel3";
            panel3.Size = new Size(884, 100);
            panel3.TabIndex = 0;
            // 
            // LFecha
            // 
            LFecha.AutoSize = true;
            LFecha.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            LFecha.ForeColor = Color.FromArgb(22, 101, 52);
            LFecha.Location = new Point(20, 14);
            LFecha.Name = "LFecha";
            LFecha.Size = new Size(46, 19);
            LFecha.TabIndex = 0;
            LFecha.Text = "Fecha";
            // 
            // DTPFecha
            // 
            DTPFecha.Enabled = false;
            DTPFecha.Font = new Font("Segoe UI", 10F);
            DTPFecha.Format = DateTimePickerFormat.Short;
            DTPFecha.Location = new Point(20, 44);
            DTPFecha.Name = "DTPFecha";
            DTPFecha.Size = new Size(200, 25);
            DTPFecha.TabIndex = 1;
            // 
            // LForma
            // 
            LForma.AutoSize = true;
            LForma.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            LForma.ForeColor = Color.FromArgb(22, 101, 52);
            LForma.Location = new Point(260, 14);
            LForma.Name = "LForma";
            LForma.Size = new Size(98, 19);
            LForma.TabIndex = 2;
            LForma.Text = "Forma de pago";
            // 
            // CUFormaDePago
            // 
            CUFormaDePago.Location = new Point(260, 44);
            CUFormaDePago.Name = "CUFormaDePago";
            CUFormaDePago.Size = new Size(220, 25);
            CUFormaDePago.TabIndex = 3;
            CUFormaDePago.Load += CUFormaDePago_Load;
            // 
            // panel4 (búsqueda de producto)
            // 
            panel4.BackColor = Color.White;
            panel4.BorderStyle = BorderStyle.FixedSingle;
            panel4.Controls.Add(BBuscarProducto);
            panel4.Controls.Add(TBDescripcion);
            panel4.Controls.Add(LDesc);
            panel4.Controls.Add(TBProducto);
            panel4.Controls.Add(LProducto);
            panel4.Dock = DockStyle.Top;
            panel4.Name = "panel4";
            panel4.Size = new Size(884, 90);
            panel4.TabIndex = 2;
            // 
            // LProducto
            // 
            LProducto.AutoSize = true;
            LProducto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            LProducto.ForeColor = Color.FromArgb(22, 101, 52);
            LProducto.Location = new Point(20, 14);
            LProducto.Name = "LProducto";
            LProducto.Size = new Size(66, 19);
            LProducto.TabIndex = 0;
            LProducto.Text = "Producto";
            // 
            // TBProducto
            // 
            TBProducto.Font = new Font("Segoe UI", 10F);
            TBProducto.Location = new Point(20, 42);
            TBProducto.Name = "TBProducto";
            TBProducto.Size = new Size(170, 25);
            TBProducto.TabIndex = 1;
            // 
            // LDesc
            // 
            LDesc.AutoSize = true;
            LDesc.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            LDesc.ForeColor = Color.FromArgb(22, 101, 52);
            LDesc.Location = new Point(210, 14);
            LDesc.Name = "LDesc";
            LDesc.Size = new Size(83, 19);
            LDesc.TabIndex = 2;
            LDesc.Text = "Descripción";
            // 
            // TBDescripcion
            // 
            TBDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            TBDescripcion.Font = new Font("Segoe UI", 10F);
            TBDescripcion.Location = new Point(210, 42);
            TBDescripcion.Name = "TBDescripcion";
            TBDescripcion.Size = new Size(520, 25);
            TBDescripcion.TabIndex = 3;
            // 
            // BBuscarProducto
            // 
            BBuscarProducto.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BBuscarProducto.BackColor = Color.FromArgb(22, 101, 52);
            BBuscarProducto.Cursor = Cursors.Hand;
            BBuscarProducto.FlatAppearance.BorderSize = 0;
            BBuscarProducto.FlatStyle = FlatStyle.Flat;
            BBuscarProducto.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BBuscarProducto.ForeColor = Color.White;
            BBuscarProducto.Location = new Point(760, 38);
            BBuscarProducto.Name = "BBuscarProducto";
            BBuscarProducto.Size = new Size(104, 32);
            BBuscarProducto.TabIndex = 4;
            BBuscarProducto.Text = "Buscar";
            BBuscarProducto.UseVisualStyleBackColor = false;
            BBuscarProducto.Click += BBuscarProducto_Click;
            // 
            // dgvDetalleVenta
            // 
            dgvDetalleVenta.AllowUserToAddRows = false;
            dgvDetalleVenta.AllowUserToDeleteRows = false;
            dgvDetalleVenta.AllowUserToResizeRows = false;
            dgvDetalleVenta.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalleVenta.BackgroundColor = Color.White;
            dgvDetalleVenta.BorderStyle = BorderStyle.FixedSingle;
            dgvDetalleVenta.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(22, 101, 52);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(22, 101, 52);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvDetalleVenta.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvDetalleVenta.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDetalleVenta.ColumnHeadersHeight = 36;
            dgvDetalleVenta.Columns.AddRange(new DataGridViewColumn[] { id_producto, producto_descripcion, producto_cantidad, producto_precio });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(187, 230, 200);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvDetalleVenta.DefaultCellStyle = dataGridViewCellStyle2;
            dgvDetalleVenta.Dock = DockStyle.Fill;
            dgvDetalleVenta.EnableHeadersVisualStyles = false;
            dgvDetalleVenta.GridColor = Color.FromArgb(214, 237, 222);
            dgvDetalleVenta.Name = "dgvDetalleVenta";
            dgvDetalleVenta.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(187, 230, 200);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dgvDetalleVenta.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvDetalleVenta.RowTemplate.Height = 30;
            dgvDetalleVenta.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalleVenta.Size = new Size(884, 570);
            dgvDetalleVenta.TabIndex = 4;
            // 
            // id_producto
            // 
            id_producto.HeaderText = "id_producto";
            id_producto.Name = "id_producto";
            id_producto.Visible = false;
            // 
            // producto_descripcion
            // 
            producto_descripcion.FillWeight = 50F;
            producto_descripcion.HeaderText = "Descripción";
            producto_descripcion.Name = "producto_descripcion";
            // 
            // producto_cantidad
            // 
            producto_cantidad.FillWeight = 20F;
            producto_cantidad.HeaderText = "Cantidad";
            producto_cantidad.Name = "producto_cantidad";
            // 
            // producto_precio
            // 
            producto_precio.FillWeight = 30F;
            producto_precio.HeaderText = "Precio";
            producto_precio.Name = "producto_precio";
            // 
            // panelPie (botón de venta)
            // 
            panelPie.Controls.Add(BVenta);
            panelPie.Dock = DockStyle.Bottom;
            panelPie.Name = "panelPie";
            panelPie.Size = new Size(884, 70);
            panelPie.TabIndex = 5;
            // 
            // BVenta
            // 
            BVenta.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BVenta.BackColor = Color.FromArgb(22, 101, 52);
            BVenta.Cursor = Cursors.Hand;
            BVenta.FlatAppearance.BorderSize = 0;
            BVenta.FlatStyle = FlatStyle.Flat;
            BVenta.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            BVenta.ForeColor = Color.White;
            BVenta.Location = new Point(664, 16);
            BVenta.Name = "BVenta";
            BVenta.Size = new Size(220, 46);
            BVenta.TabIndex = 0;
            BVenta.Text = "Realizar venta";
            BVenta.UseVisualStyleBackColor = false;
            BVenta.Click += BVenta_Click;
            // 
            // panel2 (tarjeta del cliente)
            // 
            panel2.BackColor = Color.White;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(LTelefono);
            panel2.Controls.Add(TBTelefono);
            panel2.Controls.Add(BCancelar);
            panel2.Controls.Add(BAceptar);
            panel2.Controls.Add(label11);
            panel2.Controls.Add(TBDniSearch);
            panel2.Controls.Add(BBuscarCliente);
            panel2.Controls.Add(button2);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(TBDomicilio);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(TBDni);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(TBApellido);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Controls.Add(TBNombre);
            panel2.Dock = DockStyle.Right;
            panel2.Name = "panel2";
            panel2.Size = new Size(520, 846);
            panel2.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(22, 101, 52);
            label2.Location = new Point(24, 16);
            label2.Name = "label2";
            label2.Size = new Size(157, 28);
            label2.TabIndex = 0;
            label2.Text = "Datos del cliente";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label11.ForeColor = Color.FromArgb(22, 101, 52);
            label11.Location = new Point(24, 66);
            label11.Name = "label11";
            label11.Size = new Size(117, 19);
            label11.TabIndex = 1;
            label11.Text = "Buscar por DNI";
            // 
            // TBDniSearch
            // 
            TBDniSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            TBDniSearch.Font = new Font("Segoe UI", 10F);
            TBDniSearch.Location = new Point(24, 92);
            TBDniSearch.Name = "TBDniSearch";
            TBDniSearch.Size = new Size(340, 25);
            TBDniSearch.TabIndex = 2;
            // 
            // BBuscarCliente
            // 
            BBuscarCliente.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BBuscarCliente.BackColor = Color.FromArgb(22, 101, 52);
            BBuscarCliente.Cursor = Cursors.Hand;
            BBuscarCliente.FlatAppearance.BorderSize = 0;
            BBuscarCliente.FlatStyle = FlatStyle.Flat;
            BBuscarCliente.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BBuscarCliente.ForeColor = Color.White;
            BBuscarCliente.Location = new Point(376, 90);
            BBuscarCliente.Name = "BBuscarCliente";
            BBuscarCliente.Size = new Size(114, 29);
            BBuscarCliente.TabIndex = 3;
            BBuscarCliente.Text = "Buscar cliente";
            BBuscarCliente.UseVisualStyleBackColor = false;
            BBuscarCliente.Click += BBuscarCliente_Click;
            // 
            // label3 / TBNombre
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(24, 168);
            label3.Name = "label3";
            label3.Size = new Size(64, 19);
            label3.TabIndex = 4;
            label3.Text = "Nombre";
            TBNombre.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            TBNombre.Enabled = false;
            TBNombre.Font = new Font("Segoe UI", 10F);
            TBNombre.Location = new Point(150, 165);
            TBNombre.Name = "TBNombre";
            TBNombre.Size = new Size(340, 25);
            TBNombre.TabIndex = 5;
            TBNombre.KeyPress += TBNombre_KeyPress;
            // 
            // label4 / TBApellido
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(24, 220);
            label4.Name = "label4";
            label4.Size = new Size(62, 19);
            label4.TabIndex = 6;
            label4.Text = "Apellido";
            TBApellido.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            TBApellido.Enabled = false;
            TBApellido.Font = new Font("Segoe UI", 10F);
            TBApellido.Location = new Point(150, 217);
            TBApellido.Name = "TBApellido";
            TBApellido.Size = new Size(340, 25);
            TBApellido.TabIndex = 7;
            TBApellido.KeyPress += TBApellido_KeyPress;
            // 
            // label5 / TBDni
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F);
            label5.Location = new Point(24, 272);
            label5.Name = "label5";
            label5.Size = new Size(32, 19);
            label5.TabIndex = 8;
            label5.Text = "DNI";
            TBDni.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            TBDni.Enabled = false;
            TBDni.Font = new Font("Segoe UI", 10F);
            TBDni.Location = new Point(150, 269);
            TBDni.Name = "TBDni";
            TBDni.Size = new Size(340, 25);
            TBDni.TabIndex = 9;
            TBDni.KeyPress += TBDni_KeyPress;
            // 
            // label6 / TBDomicilio
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F);
            label6.Location = new Point(24, 324);
            label6.Name = "label6";
            label6.Size = new Size(68, 19);
            label6.TabIndex = 10;
            label6.Text = "Domicilio";
            TBDomicilio.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            TBDomicilio.Enabled = false;
            TBDomicilio.Font = new Font("Segoe UI", 10F);
            TBDomicilio.Location = new Point(150, 321);
            TBDomicilio.Name = "TBDomicilio";
            TBDomicilio.Size = new Size(340, 25);
            TBDomicilio.TabIndex = 11;
            // 
            // LTelefono / TBTelefono
            // 
            LTelefono.AutoSize = true;
            LTelefono.Font = new Font("Segoe UI", 10F);
            LTelefono.Location = new Point(24, 376);
            LTelefono.Name = "LTelefono";
            LTelefono.Size = new Size(64, 19);
            LTelefono.TabIndex = 12;
            LTelefono.Text = "Teléfono";
            TBTelefono.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            TBTelefono.Enabled = false;
            TBTelefono.Font = new Font("Segoe UI", 10F);
            TBTelefono.Location = new Point(150, 373);
            TBTelefono.Name = "TBTelefono";
            TBTelefono.Size = new Size(340, 25);
            TBTelefono.TabIndex = 13;
            // 
            // button2 (Agregar cliente)
            // 
            button2.BackColor = Color.FromArgb(22, 101, 52);
            button2.Cursor = Cursors.Hand;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(24, 436);
            button2.Name = "button2";
            button2.Size = new Size(150, 34);
            button2.TabIndex = 14;
            button2.Text = "Agregar cliente";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // BAceptar
            // 
            BAceptar.BackColor = Color.FromArgb(22, 101, 52);
            BAceptar.Cursor = Cursors.Hand;
            BAceptar.FlatAppearance.BorderSize = 0;
            BAceptar.FlatStyle = FlatStyle.Flat;
            BAceptar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BAceptar.ForeColor = Color.White;
            BAceptar.Location = new Point(186, 436);
            BAceptar.Name = "BAceptar";
            BAceptar.Size = new Size(150, 34);
            BAceptar.TabIndex = 15;
            BAceptar.Text = "Aceptar";
            BAceptar.UseVisualStyleBackColor = false;
            BAceptar.Click += BAceptar_Click;
            // 
            // BCancelar
            // 
            BCancelar.BackColor = Color.White;
            BCancelar.Cursor = Cursors.Hand;
            BCancelar.FlatAppearance.BorderColor = Color.FromArgb(22, 101, 52);
            BCancelar.FlatAppearance.BorderSize = 1;
            BCancelar.FlatStyle = FlatStyle.Flat;
            BCancelar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            BCancelar.ForeColor = Color.FromArgb(22, 101, 52);
            BCancelar.Location = new Point(348, 436);
            BCancelar.Name = "BCancelar";
            BCancelar.Size = new Size(142, 34);
            BCancelar.TabIndex = 16;
            BCancelar.Text = "Cancelar";
            BCancelar.UseVisualStyleBackColor = false;
            BCancelar.Click += BCancelar_Click;
            // 
            // Ventas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 247, 240);
            ClientSize = new Size(1464, 956);
            Controls.Add(panel6);
            Controls.Add(panel5);
            Name = "Ventas";
            Text = "Ventas";
            Load += Ventas_Load;
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel6.ResumeLayout(false);
            panelIzq.ResumeLayout(false);
            panelPie.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDetalleVenta).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label LVentas;
        private Panel panel5;
        private Panel panel6;
        private Panel panelIzq;
        private Panel spacerV;
        private Panel spacer1;
        private Panel spacer2;
        private Panel panelPie;
        private DataGridView dgvDetalleVenta;
        private Panel panel4;
        private Button BBuscarProducto;
        private TextBox TBDescripcion;
        private Label LDesc;
        private TextBox TBProducto;
        private Label LProducto;
        private Button BVenta;
        private Panel panel3;
        private Label LForma;
        private DateTimePicker DTPFecha;
        private Label LFecha;
        private Panel panel2;
        private Button BCancelar;
        private Button BAceptar;
        private Label label11;
        private TextBox TBDniSearch;
        private Button BBuscarCliente;
        private Button button2;
        private Label label6;
        private TextBox TBDomicilio;
        private Label label5;
        private TextBox TBDni;
        private Label label4;
        private TextBox TBApellido;
        private Label label3;
        private Label label2;
        private TextBox TBNombre;
        private DataGridViewTextBoxColumn id_producto;
        private DataGridViewTextBoxColumn producto_descripcion;
        private DataGridViewTextBoxColumn producto_cantidad;
        private DataGridViewTextBoxColumn producto_precio;
        private Label LTelefono;
        private TextBox TBTelefono;
        private Controles.CUFormaDePago CUFormaDePago;
    }
}