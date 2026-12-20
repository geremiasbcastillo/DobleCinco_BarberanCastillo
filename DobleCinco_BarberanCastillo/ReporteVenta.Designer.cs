namespace DobleCinco_BarberanCastillo
{
    partial class ReporteVenta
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
            components = new System.ComponentModel.Container();
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            panel1 = new Panel();
            LVentas = new Label();
            panel2 = new Panel();
            panelIzq = new Panel();
            spacerDet = new Panel();
            panelDetalle = new Panel();
            dgvVentas = new DataGridView();
            label4 = new Label();
            panel3 = new Panel();
            BGenerar = new Button();
            BLimpiar = new Button();
            button1 = new Button();
            DTFechaHasta = new DateTimePicker();
            DTFechaDesde = new DateTimePicker();
            CBVendedor = new ComboBox();
            label5 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            LDetTitulo = new Label();
            LDetVacio = new Label();
            LCapNro = new Label();
            LDetNro = new Label();
            LCapFecha = new Label();
            LDetFecha = new Label();
            LCapVendedor = new Label();
            LDetVendedor = new Label();
            LCapCliente = new Label();
            LDetCliente = new Label();
            LCapProductos = new Label();
            dgvDetalle = new DataGridView();
            det_producto = new DataGridViewTextBoxColumn();
            det_cantidad = new DataGridViewTextBoxColumn();
            det_precio = new DataGridViewTextBoxColumn();
            det_subtotal = new DataGridViewTextBoxColumn();
            LDetTotalTxt = new Label();
            LDetTotal = new Label();
            bindingSource1 = new BindingSource(components);
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panelIzq.SuspendLayout();
            panelDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).BeginInit();
            SuspendLayout();
            // 
            // panel1 (encabezado)
            // 
            panel1.BackColor = Color.FromArgb(20, 83, 45);
            panel1.Controls.Add(LVentas);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(20, 20);
            panel1.Name = "panel1";
            panel1.Size = new Size(1200, 66);
            panel1.TabIndex = 0;
            // 
            // LVentas
            // 
            LVentas.AutoSize = true;
            LVentas.Font = new Font("Segoe UI Semibold", 18F);
            LVentas.ForeColor = Color.White;
            LVentas.Location = new Point(22, 14);
            LVentas.Name = "LVentas";
            LVentas.Size = new Size(294, 46);
            LVentas.TabIndex = 2;
            LVentas.Text = "Reporte de Ventas";
            LVentas.Click += LVentas_Click;
            // 
            // panel2 (contenedor: listado a la izquierda, detalle a la derecha)
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(panelIzq);
            panel2.Controls.Add(spacerDet);
            panel2.Controls.Add(panelDetalle);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(20, 86);
            panel2.Name = "panel2";
            panel2.Size = new Size(1200, 704);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // panelIzq (filtros + listado)
            // 
            panelIzq.BackColor = Color.White;
            panelIzq.Controls.Add(dgvVentas);
            panelIzq.Controls.Add(label4);
            panelIzq.Controls.Add(panel3);
            panelIzq.Dock = DockStyle.Fill;
            panelIzq.Name = "panelIzq";
            panelIzq.Size = new Size(804, 704);
            panelIzq.TabIndex = 0;
            // 
            // spacerDet
            // 
            spacerDet.Dock = DockStyle.Right;
            spacerDet.Name = "spacerDet";
            spacerDet.Size = new Size(16, 704);
            spacerDet.TabIndex = 1;
            // 
            // panelDetalle (detalle de la venta seleccionada)
            // 
            panelDetalle.BackColor = Color.FromArgb(249, 250, 251);
            panelDetalle.Controls.Add(LDetVacio);
            panelDetalle.Controls.Add(LDetTitulo);
            panelDetalle.Controls.Add(LCapNro);
            panelDetalle.Controls.Add(LDetNro);
            panelDetalle.Controls.Add(LCapFecha);
            panelDetalle.Controls.Add(LDetFecha);
            panelDetalle.Controls.Add(LCapVendedor);
            panelDetalle.Controls.Add(LDetVendedor);
            panelDetalle.Controls.Add(LCapCliente);
            panelDetalle.Controls.Add(LDetCliente);
            panelDetalle.Controls.Add(LCapProductos);
            panelDetalle.Controls.Add(dgvDetalle);
            panelDetalle.Controls.Add(LDetTotalTxt);
            panelDetalle.Controls.Add(LDetTotal);
            panelDetalle.Dock = DockStyle.Right;
            panelDetalle.Name = "panelDetalle";
            panelDetalle.Size = new Size(380, 704);
            panelDetalle.TabIndex = 2;
            // 
            // LDetTitulo
            // 
            LDetTitulo.AutoSize = true;
            LDetTitulo.Font = new Font("Segoe UI Semibold", 12F);
            LDetTitulo.ForeColor = Color.FromArgb(20, 83, 45);
            LDetTitulo.Location = new Point(16, 16);
            LDetTitulo.Name = "LDetTitulo";
            LDetTitulo.Size = new Size(157, 21);
            LDetTitulo.TabIndex = 0;
            LDetTitulo.Text = "Detalle de la venta";
            // 
            // LDetVacio (se ve solo si no hay venta seleccionada)
            // 
            LDetVacio.Font = new Font("Segoe UI", 10F);
            LDetVacio.ForeColor = Color.FromArgb(107, 114, 128);
            LDetVacio.Location = new Point(16, 230);
            LDetVacio.Name = "LDetVacio";
            LDetVacio.Size = new Size(348, 60);
            LDetVacio.TabIndex = 1;
            LDetVacio.Text = "Seleccione una venta del listado para ver su detalle.";
            LDetVacio.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // LCapNro / LDetNro
            // 
            LCapNro.AutoSize = true;
            LCapNro.Font = new Font("Segoe UI", 9F);
            LCapNro.ForeColor = Color.FromArgb(107, 114, 128);
            LCapNro.Location = new Point(16, 60);
            LCapNro.Name = "LCapNro";
            LCapNro.Size = new Size(64, 15);
            LCapNro.TabIndex = 2;
            LCapNro.Text = "Nro. venta";
            LDetNro.AutoEllipsis = true;
            LDetNro.Font = new Font("Segoe UI Semibold", 10.5F);
            LDetNro.ForeColor = Color.FromArgb(31, 41, 55);
            LDetNro.Location = new Point(16, 78);
            LDetNro.Name = "LDetNro";
            LDetNro.Size = new Size(165, 22);
            LDetNro.TabIndex = 3;
            // 
            // LCapFecha / LDetFecha
            // 
            LCapFecha.AutoSize = true;
            LCapFecha.Font = new Font("Segoe UI", 9F);
            LCapFecha.ForeColor = Color.FromArgb(107, 114, 128);
            LCapFecha.Location = new Point(196, 60);
            LCapFecha.Name = "LCapFecha";
            LCapFecha.Size = new Size(38, 15);
            LCapFecha.TabIndex = 4;
            LCapFecha.Text = "Fecha";
            LDetFecha.AutoEllipsis = true;
            LDetFecha.Font = new Font("Segoe UI Semibold", 10.5F);
            LDetFecha.ForeColor = Color.FromArgb(31, 41, 55);
            LDetFecha.Location = new Point(196, 78);
            LDetFecha.Name = "LDetFecha";
            LDetFecha.Size = new Size(168, 22);
            LDetFecha.TabIndex = 5;
            // 
            // LCapVendedor / LDetVendedor
            // 
            LCapVendedor.AutoSize = true;
            LCapVendedor.Font = new Font("Segoe UI", 9F);
            LCapVendedor.ForeColor = Color.FromArgb(107, 114, 128);
            LCapVendedor.Location = new Point(16, 112);
            LCapVendedor.Name = "LCapVendedor";
            LCapVendedor.Size = new Size(54, 15);
            LCapVendedor.TabIndex = 6;
            LCapVendedor.Text = "Vendedor";
            LDetVendedor.AutoEllipsis = true;
            LDetVendedor.Font = new Font("Segoe UI Semibold", 10.5F);
            LDetVendedor.ForeColor = Color.FromArgb(31, 41, 55);
            LDetVendedor.Location = new Point(16, 130);
            LDetVendedor.Name = "LDetVendedor";
            LDetVendedor.Size = new Size(165, 22);
            LDetVendedor.TabIndex = 7;
            // 
            // LCapCliente / LDetCliente
            // 
            LCapCliente.AutoSize = true;
            LCapCliente.Font = new Font("Segoe UI", 9F);
            LCapCliente.ForeColor = Color.FromArgb(107, 114, 128);
            LCapCliente.Location = new Point(196, 112);
            LCapCliente.Name = "LCapCliente";
            LCapCliente.Size = new Size(44, 15);
            LCapCliente.TabIndex = 8;
            LCapCliente.Text = "Cliente";
            LDetCliente.AutoEllipsis = true;
            LDetCliente.Font = new Font("Segoe UI Semibold", 10.5F);
            LDetCliente.ForeColor = Color.FromArgb(31, 41, 55);
            LDetCliente.Location = new Point(196, 130);
            LDetCliente.Name = "LDetCliente";
            LDetCliente.Size = new Size(168, 22);
            LDetCliente.TabIndex = 9;
            // 
            // LCapProductos
            // 
            LCapProductos.AutoSize = true;
            LCapProductos.Font = new Font("Segoe UI Semibold", 10F);
            LCapProductos.ForeColor = Color.FromArgb(20, 83, 45);
            LCapProductos.Location = new Point(16, 172);
            LCapProductos.Name = "LCapProductos";
            LCapProductos.Size = new Size(67, 19);
            LCapProductos.TabIndex = 10;
            LCapProductos.Text = "Productos";
            // 
            // dgvDetalle
            // 
            dgvDetalle.AllowUserToAddRows = false;
            dgvDetalle.AllowUserToDeleteRows = false;
            dgvDetalle.AllowUserToResizeRows = false;
            dgvDetalle.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dgvDetalle.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dgvDetalle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDetalle.BackgroundColor = Color.White;
            dgvDetalle.BorderStyle = BorderStyle.None;
            dgvDetalle.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDetalle.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.FromArgb(20, 83, 45);
            dataGridViewCellStyle5.Font = new Font("Segoe UI Semibold", 9F);
            dataGridViewCellStyle5.ForeColor = Color.White;
            dataGridViewCellStyle5.Padding = new Padding(4, 0, 0, 0);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(20, 83, 45);
            dataGridViewCellStyle5.SelectionForeColor = Color.White;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.True;
            dgvDetalle.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            dgvDetalle.ColumnHeadersHeight = 34;
            dgvDetalle.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvDetalle.Columns.AddRange(new DataGridViewColumn[] { det_producto, det_cantidad, det_precio, det_subtotal });
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle6.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle6.Padding = new Padding(4, 0, 0, 0);
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.False;
            dgvDetalle.DefaultCellStyle = dataGridViewCellStyle6;
            dgvDetalle.EnableHeadersVisualStyles = false;
            dgvDetalle.GridColor = Color.FromArgb(229, 231, 235);
            dgvDetalle.Location = new Point(16, 196);
            dgvDetalle.MultiSelect = false;
            dgvDetalle.Name = "dgvDetalle";
            dgvDetalle.ReadOnly = true;
            dgvDetalle.RowHeadersVisible = false;
            dgvDetalle.RowTemplate.Height = 32;
            dgvDetalle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetalle.Size = new Size(348, 414);
            dgvDetalle.TabIndex = 11;
            // 
            // columnas del detalle
            // 
            det_producto.FillWeight = 46F;
            det_producto.HeaderText = "Producto";
            det_producto.Name = "det_producto";
            det_cantidad.FillWeight = 16F;
            det_cantidad.HeaderText = "Cant.";
            det_cantidad.Name = "det_cantidad";
            det_precio.FillWeight = 19F;
            det_precio.HeaderText = "Precio";
            det_precio.Name = "det_precio";
            det_subtotal.FillWeight = 22F;
            det_subtotal.HeaderText = "Subtotal";
            det_subtotal.Name = "det_subtotal";
            // 
            // LDetTotalTxt / LDetTotal
            // 
            LDetTotalTxt.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LDetTotalTxt.AutoSize = true;
            LDetTotalTxt.Font = new Font("Segoe UI Semibold", 12F);
            LDetTotalTxt.ForeColor = Color.FromArgb(20, 83, 45);
            LDetTotalTxt.Location = new Point(16, 640);
            LDetTotalTxt.Name = "LDetTotalTxt";
            LDetTotalTxt.Size = new Size(48, 21);
            LDetTotalTxt.TabIndex = 12;
            LDetTotalTxt.Text = "Total";
            LDetTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            LDetTotal.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            LDetTotal.ForeColor = Color.FromArgb(22, 101, 52);
            LDetTotal.Location = new Point(120, 632);
            LDetTotal.Name = "LDetTotal";
            LDetTotal.Size = new Size(244, 38);
            LDetTotal.TabIndex = 13;
            LDetTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // panel3 (filtros: fecha desde/hasta y vendedor)
            // 
            panel3.BackColor = Color.FromArgb(249, 250, 251);
            panel3.Controls.Add(BGenerar);
            panel3.Controls.Add(BLimpiar);
            panel3.Controls.Add(button1);
            panel3.Controls.Add(CBVendedor);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(DTFechaHasta);
            panel3.Controls.Add(DTFechaDesde);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(label1);
            panel3.Location = new Point(24, 20);
            panel3.Name = "panel3";
            panel3.Size = new Size(850, 112);
            panel3.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Semibold", 12F);
            label1.ForeColor = Color.FromArgb(20, 83, 45);
            label1.Location = new Point(16, 12);
            label1.Name = "label1";
            label1.Size = new Size(119, 25);
            label1.TabIndex = 0;
            label1.Text = "Filtrar por fecha";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9.5F);
            label2.ForeColor = Color.FromArgb(107, 114, 128);
            label2.Location = new Point(16, 50);
            label2.Name = "label2";
            label2.Size = new Size(144, 25);
            label2.TabIndex = 1;
            label2.Text = "Desde";
            // 
            // DTFechaDesde
            // 
            DTFechaDesde.CalendarMonthBackground = Color.White;
            DTFechaDesde.ShowCheckBox = true;
            DTFechaDesde.Checked = false;
            DTFechaDesde.Font = new Font("Segoe UI", 11F);
            DTFechaDesde.Format = DateTimePickerFormat.Short;
            DTFechaDesde.Location = new Point(18, 72);
            DTFechaDesde.Name = "DTFechaDesde";
            DTFechaDesde.Size = new Size(180, 27);
            DTFechaDesde.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F);
            label3.ForeColor = Color.FromArgb(107, 114, 128);
            label3.Location = new Point(226, 50);
            label3.Name = "label3";
            label3.Size = new Size(68, 25);
            label3.TabIndex = 2;
            label3.Text = "Hasta";
            // 
            // DTFechaHasta
            // 
            DTFechaHasta.CalendarMonthBackground = Color.White;
            DTFechaHasta.ShowCheckBox = true;
            DTFechaHasta.Checked = false;
            DTFechaHasta.Font = new Font("Segoe UI", 11F);
            DTFechaHasta.Format = DateTimePickerFormat.Short;
            DTFechaHasta.Location = new Point(228, 72);
            DTFechaHasta.Name = "DTFechaHasta";
            DTFechaHasta.Size = new Size(180, 27);
            DTFechaHasta.TabIndex = 1;
            // 
            // label5 (solo se ve si NO es vendedor)
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9.5F);
            label5.ForeColor = Color.FromArgb(107, 114, 128);
            label5.Location = new Point(436, 50);
            label5.Name = "label5";
            label5.Size = new Size(54, 15);
            label5.TabIndex = 4;
            label5.Text = "Vendedor";
            // 
            // CBVendedor (solo se ve si NO es vendedor)
            // 
            CBVendedor.DropDownStyle = ComboBoxStyle.DropDownList;
            CBVendedor.Font = new Font("Segoe UI", 11F);
            CBVendedor.FormattingEnabled = true;
            CBVendedor.Location = new Point(438, 72);
            CBVendedor.Name = "CBVendedor";
            CBVendedor.Size = new Size(170, 28);
            CBVendedor.TabIndex = 2;
            // 
            // BGenerar
            // 
            BGenerar.BackColor = Color.FromArgb(22, 163, 74);
            BGenerar.Cursor = Cursors.Hand;
            BGenerar.FlatAppearance.BorderSize = 0;
            BGenerar.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            BGenerar.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BGenerar.FlatStyle = FlatStyle.Flat;
            BGenerar.Font = new Font("Segoe UI Semibold", 10F);
            BGenerar.ForeColor = Color.White;
            BGenerar.Location = new Point(622, 70);
            BGenerar.Name = "BGenerar";
            BGenerar.Size = new Size(100, 32);
            BGenerar.TabIndex = 3;
            BGenerar.Text = "Generar";
            BGenerar.UseVisualStyleBackColor = false;
            BGenerar.Click += BGenerar_Click;
            // 
            // BLimpiar (restablece los filtros)
            // 
            BLimpiar.BackColor = Color.FromArgb(229, 231, 235);
            BLimpiar.Cursor = Cursors.Hand;
            BLimpiar.FlatAppearance.BorderSize = 0;
            BLimpiar.FlatAppearance.MouseDownBackColor = Color.FromArgb(209, 213, 219);
            BLimpiar.FlatAppearance.MouseOverBackColor = Color.FromArgb(209, 213, 219);
            BLimpiar.FlatStyle = FlatStyle.Flat;
            BLimpiar.Font = new Font("Segoe UI Semibold", 10F);
            BLimpiar.ForeColor = Color.FromArgb(31, 41, 55);
            BLimpiar.Location = new Point(732, 70);
            BLimpiar.Name = "BLimpiar";
            BLimpiar.Size = new Size(100, 32);
            BLimpiar.TabIndex = 4;
            BLimpiar.Text = "Limpiar";
            BLimpiar.UseVisualStyleBackColor = false;
            BLimpiar.Click += BLimpiar_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(22, 163, 74);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 10F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(564, 9);
            button1.Name = "button1";
            button1.Size = new Size(98, 34);
            button1.TabIndex = 5;
            button1.Text = "Generar";
            button1.UseVisualStyleBackColor = false;
            button1.Visible = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 12F);
            label4.ForeColor = Color.FromArgb(20, 83, 45);
            label4.Location = new Point(22, 152);
            label4.Name = "label4";
            label4.Size = new Size(163, 28);
            label4.TabIndex = 1;
            label4.Text = "Listado de ventas";
            // 
            // dgvVentas
            // 
            dgvVentas.AllowUserToAddRows = false;
            dgvVentas.AllowUserToDeleteRows = false;
            dgvVentas.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dgvVentas.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dgvVentas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvVentas.BackgroundColor = Color.White;
            dgvVentas.BorderStyle = BorderStyle.None;
            dgvVentas.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvVentas.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(20, 83, 45);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(20, 83, 45);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dgvVentas.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dgvVentas.ColumnHeadersHeight = 38;
            dgvVentas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dgvVentas.DefaultCellStyle = dataGridViewCellStyle3;
            dgvVentas.EnableHeadersVisualStyles = false;
            dgvVentas.GridColor = Color.FromArgb(229, 231, 235);
            dgvVentas.Location = new Point(24, 188);
            dgvVentas.MultiSelect = false;
            dgvVentas.Name = "dgvVentas";
            dgvVentas.RowHeadersVisible = false;
            dgvVentas.RowTemplate.Height = 34;
            dgvVentas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVentas.Size = new Size(756, 492);
            dgvVentas.TabIndex = 3;
            dgvVentas.SelectionChanged += dgvVentas_SelectionChanged;
            // 
            // bindingSource1
            // 
            bindingSource1.CurrentChanged += bindingSource1_CurrentChanged;
            // 
            // ReporteVenta
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1400, 840);
            Controls.Add(panel2);
            Controls.Add(panel1);
            ForeColor = Color.FromArgb(31, 41, 55);
            MinimumSize = new Size(1000, 640);
            Name = "ReporteVenta";
            Padding = new Padding(20);
            Text = "Reporte de Ventas";
            Load += ReporteVenta_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panelIzq.ResumeLayout(false);
            panelIzq.PerformLayout();
            panelDetalle.ResumeLayout(false);
            panelDetalle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvVentas).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDetalle).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)bindingSource1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label LVentas;
        private Panel panel2;
        private Panel panelIzq;
        private Panel spacerDet;
        private Panel panelDetalle;
        private Panel panel3;
        private Label label2;
        private Label label1;
        private Button button1;
        private DateTimePicker DTFechaHasta;
        private DateTimePicker DTFechaDesde;
        private ComboBox CBVendedor;
        private Label label5;
        private Label label3;
        private BindingSource bindingSource1;
        private Label label4;
        private DataGridView dgvVentas;
        private Button BGenerar;
        private Button BLimpiar;
        private Label LDetTitulo;
        private Label LDetVacio;
        private Label LCapNro;
        private Label LDetNro;
        private Label LCapFecha;
        private Label LDetFecha;
        private Label LCapVendedor;
        private Label LDetVendedor;
        private Label LCapCliente;
        private Label LDetCliente;
        private Label LCapProductos;
        private DataGridView dgvDetalle;
        private DataGridViewTextBoxColumn det_producto;
        private DataGridViewTextBoxColumn det_cantidad;
        private DataGridViewTextBoxColumn det_precio;
        private DataGridViewTextBoxColumn det_subtotal;
        private Label LDetTotalTxt;
        private Label LDetTotal;
    }
}