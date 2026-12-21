namespace DobleCinco_BarberanCastillo
{
    partial class Producto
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
            label1 = new Label();
            dataGridView1 = new DataGridView();
            id_producto = new DataGridViewTextBoxColumn();
            nombre_producto = new DataGridViewTextBoxColumn();
            descripcion_producto = new DataGridViewTextBoxColumn();
            precio_producto = new DataGridViewTextBoxColumn();
            producto_stock = new DataGridViewTextBoxColumn();
            producto_categoria = new DataGridViewTextBoxColumn();
            id_categoria = new DataGridViewTextBoxColumn();
            id_estado = new DataGridViewTextBoxColumn();
            panel5 = new Panel();
            panel1 = new Panel();
            LDatos = new Label();
            BProducto_agregar = new Button();
            BModificar = new Button();
            BEliminar = new Button();
            BAceptar = new Button();
            BCancelar = new Button();
            CBCategoria = new ComboBox();
            TBNombre = new TextBox();
            LNombre = new Label();
            LCategoria = new Label();
            TBStock = new TextBox();
            LStock = new Label();
            TBVenta = new TextBox();
            LVenta = new Label();
            TBDescripcion = new TextBox();
            LDescripcion = new Label();
            BLimpiar = new Button();
            button1 = new Button();
            comboBox1 = new ComboBox();
            CBStockEstado = new ComboBox();
            LStockEstado = new Label();
            label3 = new Label();
            label4 = new Label();
            textBox1 = new TextBox();
            LBusqueda = new Label();
            toolTip1 = new ToolTip(components);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panel5.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F);
            label1.ForeColor = Color.White;
            label1.Location = new Point(22, 14);
            label1.Name = "label1";
            label1.Size = new Size(172, 46);
            label1.TabIndex = 0;
            label1.Text = "Productos";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(249, 250, 251);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dataGridView1.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridView1.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.FromArgb(20, 83, 45);
            dataGridViewCellStyle2.Font = new Font("Segoe UI Semibold", 10F);
            dataGridViewCellStyle2.ForeColor = Color.White;
            dataGridViewCellStyle2.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(20, 83, 45);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.ColumnHeadersHeight = 38;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { id_producto, nombre_producto, descripcion_producto, precio_producto, producto_stock, producto_categoria, id_categoria, id_estado });
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle3.ForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle3.Padding = new Padding(8, 0, 0, 0);
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(220, 252, 231);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(31, 41, 55);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(229, 231, 235);
            dataGridView1.Location = new Point(24, 120);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 34;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1152, 262);
            dataGridView1.TabIndex = 6;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.RowPrePaint += dataGridView1_RowPrePaint;
            // 
            // columnas de la grilla
            // 
            id_producto.DataPropertyName = "id_producto";
            id_producto.FillWeight = 40F;
            id_producto.HeaderText = "ID";
            id_producto.Name = "id_producto";
            id_producto.ReadOnly = true;
            nombre_producto.DataPropertyName = "nombre_producto";
            nombre_producto.FillWeight = 120F;
            nombre_producto.HeaderText = "Nombre";
            nombre_producto.Name = "nombre_producto";
            nombre_producto.ReadOnly = true;
            descripcion_producto.DataPropertyName = "descripcion_producto";
            descripcion_producto.FillWeight = 200F;
            descripcion_producto.HeaderText = "Descripción";
            descripcion_producto.Name = "descripcion_producto";
            descripcion_producto.ReadOnly = true;
            precio_producto.DataPropertyName = "precio_producto";
            precio_producto.FillWeight = 60F;
            precio_producto.HeaderText = "Precio";
            precio_producto.Name = "precio_producto";
            precio_producto.ReadOnly = true;
            producto_stock.DataPropertyName = "cantidad_producto";
            producto_stock.FillWeight = 50F;
            producto_stock.HeaderText = "Stock";
            producto_stock.Name = "producto_stock";
            producto_stock.ReadOnly = true;
            producto_categoria.DataPropertyName = "nombre_categoria";
            producto_categoria.FillWeight = 80F;
            producto_categoria.HeaderText = "Categoría";
            producto_categoria.Name = "producto_categoria";
            producto_categoria.ReadOnly = true;
            id_categoria.DataPropertyName = "id_categoria";
            id_categoria.HeaderText = "IdCategoria";
            id_categoria.Name = "id_categoria";
            id_categoria.ReadOnly = true;
            id_categoria.Visible = false;
            id_estado.DataPropertyName = "id_estado";
            id_estado.HeaderText = "Estado";
            id_estado.Name = "id_estado";
            id_estado.ReadOnly = true;
            id_estado.Visible = false;
            // 
            // panel5
            // 
            panel5.BackColor = Color.FromArgb(20, 83, 45);
            panel5.Controls.Add(label1);
            panel5.Dock = DockStyle.Top;
            panel5.Location = new Point(20, 20);
            panel5.Name = "panel5";
            panel5.Size = new Size(1200, 66);
            panel5.TabIndex = 16;
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(LDatos);
            panel1.Controls.Add(BCancelar);
            panel1.Controls.Add(BAceptar);
            panel1.Controls.Add(BEliminar);
            panel1.Controls.Add(BModificar);
            panel1.Controls.Add(BProducto_agregar);
            panel1.Controls.Add(CBCategoria);
            panel1.Controls.Add(TBNombre);
            panel1.Controls.Add(LNombre);
            panel1.Controls.Add(LCategoria);
            panel1.Controls.Add(TBStock);
            panel1.Controls.Add(LStock);
            panel1.Controls.Add(TBVenta);
            panel1.Controls.Add(LVenta);
            panel1.Controls.Add(TBDescripcion);
            panel1.Controls.Add(LDescripcion);
            panel1.Controls.Add(BLimpiar);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(comboBox1);
            panel1.Controls.Add(CBStockEstado);
            panel1.Controls.Add(LStockEstado);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(LBusqueda);
            panel1.Controls.Add(dataGridView1);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(20, 86);
            panel1.Name = "panel1";
            panel1.Size = new Size(1200, 704);
            panel1.TabIndex = 17;
            // 
            // LBusqueda
            // 
            LBusqueda.AutoSize = true;
            LBusqueda.Font = new Font("Segoe UI Semibold", 12F);
            LBusqueda.ForeColor = Color.FromArgb(20, 83, 45);
            LBusqueda.Location = new Point(22, 16);
            LBusqueda.Name = "LBusqueda";
            LBusqueda.Size = new Size(93, 21);
            LBusqueda.TabIndex = 38;
            LBusqueda.Text = "Buscar por:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9.5F);
            label4.ForeColor = Color.FromArgb(107, 114, 128);
            label4.Location = new Point(22, 50);
            label4.Name = "label4";
            label4.Size = new Size(59, 19);
            label4.TabIndex = 40;
            label4.Text = "Nombre";
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.FromArgb(249, 250, 251);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.ForeColor = Color.FromArgb(31, 41, 55);
            textBox1.Location = new Point(24, 72);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(210, 27);
            textBox1.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9.5F);
            label3.ForeColor = Color.FromArgb(107, 114, 128);
            label3.Location = new Point(252, 50);
            label3.Name = "label3";
            label3.Size = new Size(61, 19);
            label3.TabIndex = 43;
            label3.Text = "Categoria";
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.FromArgb(249, 250, 251);
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox1.FlatStyle = FlatStyle.Flat;
            comboBox1.Font = new Font("Segoe UI", 11F);
            comboBox1.ForeColor = Color.FromArgb(31, 41, 55);
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(254, 72);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(170, 28);
            comboBox1.TabIndex = 2;
            // 
            // LStockEstado
            // 
            LStockEstado.AutoSize = true;
            LStockEstado.Font = new Font("Segoe UI", 9.5F);
            LStockEstado.ForeColor = Color.FromArgb(107, 114, 128);
            LStockEstado.Location = new Point(442, 50);
            LStockEstado.Name = "LStockEstado";
            LStockEstado.Size = new Size(92, 19);
            LStockEstado.TabIndex = 44;
            LStockEstado.Text = "Nivel de stock";
            // 
            // CBStockEstado
            // 
            CBStockEstado.BackColor = Color.FromArgb(249, 250, 251);
            CBStockEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            CBStockEstado.FlatStyle = FlatStyle.Flat;
            CBStockEstado.Font = new Font("Segoe UI", 11F);
            CBStockEstado.ForeColor = Color.FromArgb(31, 41, 55);
            CBStockEstado.FormattingEnabled = true;
            CBStockEstado.Items.AddRange(new object[] { "Todos", "Sin stock (0)", "Stock bajo (1 a 5)", "Stock normal (> 5)" });
            CBStockEstado.Location = new Point(444, 72);
            CBStockEstado.Name = "CBStockEstado";
            CBStockEstado.Size = new Size(180, 28);
            CBStockEstado.TabIndex = 3;
            // 
            // button1 (Buscar)
            // 
            button1.BackColor = Color.FromArgb(22, 163, 74);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI Semibold", 10F);
            button1.ForeColor = Color.White;
            button1.Location = new Point(646, 70);
            button1.Name = "button1";
            button1.Size = new Size(120, 32);
            button1.TabIndex = 4;
            button1.Text = "Buscar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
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
            BLimpiar.Location = new Point(776, 70);
            BLimpiar.Name = "BLimpiar";
            BLimpiar.Size = new Size(140, 32);
            BLimpiar.TabIndex = 5;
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
            LDatos.Size = new Size(148, 21);
            LDatos.TabIndex = 64;
            LDatos.Text = "Datos del producto";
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
            LNombre.TabIndex = 49;
            LNombre.Text = "Nombre";
            // 
            // TBNombre
            // 
            TBNombre.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TBNombre.BackColor = Color.FromArgb(249, 250, 251);
            TBNombre.BorderStyle = BorderStyle.FixedSingle;
            TBNombre.Enabled = false;
            TBNombre.Font = new Font("Segoe UI", 11F);
            TBNombre.ForeColor = Color.FromArgb(31, 41, 55);
            TBNombre.Location = new Point(24, 454);
            TBNombre.Name = "TBNombre";
            TBNombre.Size = new Size(250, 27);
            TBNombre.TabIndex = 7;
            // 
            // LDescripcion
            // 
            LDescripcion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LDescripcion.AutoSize = true;
            LDescripcion.Font = new Font("Segoe UI", 9.5F);
            LDescripcion.ForeColor = Color.FromArgb(107, 114, 128);
            LDescripcion.Location = new Point(302, 432);
            LDescripcion.Name = "LDescripcion";
            LDescripcion.Size = new Size(74, 19);
            LDescripcion.TabIndex = 50;
            LDescripcion.Text = "Descripcion";
            // 
            // TBDescripcion
            // 
            TBDescripcion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TBDescripcion.BackColor = Color.FromArgb(249, 250, 251);
            TBDescripcion.BorderStyle = BorderStyle.FixedSingle;
            TBDescripcion.Enabled = false;
            TBDescripcion.Font = new Font("Segoe UI", 11F);
            TBDescripcion.ForeColor = Color.FromArgb(31, 41, 55);
            TBDescripcion.Location = new Point(304, 454);
            TBDescripcion.Name = "TBDescripcion";
            TBDescripcion.Size = new Size(530, 27);
            TBDescripcion.TabIndex = 8;
            // 
            // LVenta
            // 
            LVenta.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LVenta.AutoSize = true;
            LVenta.Font = new Font("Segoe UI", 9.5F);
            LVenta.ForeColor = Color.FromArgb(107, 114, 128);
            LVenta.Location = new Point(22, 496);
            LVenta.Name = "LVenta";
            LVenta.Size = new Size(77, 19);
            LVenta.TabIndex = 54;
            LVenta.Text = "Precio venta";
            // 
            // TBVenta
            // 
            TBVenta.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TBVenta.BackColor = Color.FromArgb(249, 250, 251);
            TBVenta.BorderStyle = BorderStyle.FixedSingle;
            TBVenta.Enabled = false;
            TBVenta.Font = new Font("Segoe UI", 11F);
            TBVenta.ForeColor = Color.FromArgb(31, 41, 55);
            TBVenta.Location = new Point(24, 518);
            TBVenta.Name = "TBVenta";
            TBVenta.Size = new Size(250, 27);
            TBVenta.TabIndex = 9;
            TBVenta.KeyPress += TBVenta_KeyPress;
            // 
            // LStock
            // 
            LStock.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LStock.AutoSize = true;
            LStock.Font = new Font("Segoe UI", 9.5F);
            LStock.ForeColor = Color.FromArgb(107, 114, 128);
            LStock.Location = new Point(302, 496);
            LStock.Name = "LStock";
            LStock.Size = new Size(38, 19);
            LStock.TabIndex = 56;
            LStock.Text = "Stock";
            // 
            // TBStock
            // 
            TBStock.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            TBStock.BackColor = Color.FromArgb(249, 250, 251);
            TBStock.BorderStyle = BorderStyle.FixedSingle;
            TBStock.Enabled = false;
            TBStock.Font = new Font("Segoe UI", 11F);
            TBStock.ForeColor = Color.FromArgb(31, 41, 55);
            TBStock.Location = new Point(304, 518);
            TBStock.Name = "TBStock";
            TBStock.Size = new Size(250, 27);
            TBStock.TabIndex = 10;
            TBStock.KeyPress += TBStock_KeyPress;
            // 
            // LCategoria
            // 
            LCategoria.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            LCategoria.AutoSize = true;
            LCategoria.Font = new Font("Segoe UI", 9.5F);
            LCategoria.ForeColor = Color.FromArgb(107, 114, 128);
            LCategoria.Location = new Point(582, 496);
            LCategoria.Name = "LCategoria";
            LCategoria.Size = new Size(61, 19);
            LCategoria.TabIndex = 60;
            LCategoria.Text = "Categoria";
            // 
            // CBCategoria
            // 
            CBCategoria.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            CBCategoria.BackColor = Color.FromArgb(249, 250, 251);
            CBCategoria.DropDownStyle = ComboBoxStyle.DropDownList;
            CBCategoria.Enabled = false;
            CBCategoria.FlatStyle = FlatStyle.Flat;
            CBCategoria.Font = new Font("Segoe UI", 11F);
            CBCategoria.ForeColor = Color.FromArgb(31, 41, 55);
            CBCategoria.FormattingEnabled = true;
            CBCategoria.Location = new Point(584, 518);
            CBCategoria.Name = "CBCategoria";
            CBCategoria.Size = new Size(250, 28);
            CBCategoria.TabIndex = 11;
            // 
            // BProducto_agregar
            // 
            BProducto_agregar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BProducto_agregar.BackColor = Color.FromArgb(22, 163, 74);
            BProducto_agregar.Cursor = Cursors.Hand;
            BProducto_agregar.FlatAppearance.BorderSize = 0;
            BProducto_agregar.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            BProducto_agregar.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BProducto_agregar.FlatStyle = FlatStyle.Flat;
            BProducto_agregar.Font = new Font("Segoe UI Semibold", 10.5F);
            BProducto_agregar.ForeColor = Color.White;
            BProducto_agregar.Location = new Point(990, 454);
            BProducto_agregar.Name = "BProducto_agregar";
            BProducto_agregar.Size = new Size(186, 40);
            BProducto_agregar.TabIndex = 12;
            BProducto_agregar.Text = "Agregar producto";
            BProducto_agregar.UseVisualStyleBackColor = false;
            BProducto_agregar.Click += BProducto_agregar_Click;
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
            BModificar.TabIndex = 13;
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
            BEliminar.TabIndex = 14;
            BEliminar.Text = "Dar de baja / Dar de alta";
            BEliminar.UseVisualStyleBackColor = false;
            BEliminar.Click += BEliminar_Click;
            // 
            // BAceptar
            // 
            BAceptar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            BAceptar.BackColor = Color.FromArgb(22, 163, 74);
            BAceptar.Cursor = Cursors.Hand;
            BAceptar.Enabled = false;
            BAceptar.FlatAppearance.BorderSize = 0;
            BAceptar.FlatAppearance.MouseDownBackColor = Color.FromArgb(21, 128, 61);
            BAceptar.FlatAppearance.MouseOverBackColor = Color.FromArgb(21, 128, 61);
            BAceptar.FlatStyle = FlatStyle.Flat;
            BAceptar.Font = new Font("Segoe UI Semibold", 10.5F);
            BAceptar.ForeColor = Color.White;
            BAceptar.Location = new Point(24, 638);
            BAceptar.Name = "BAceptar";
            BAceptar.Size = new Size(150, 38);
            BAceptar.TabIndex = 15;
            BAceptar.Text = "Aceptar";
            BAceptar.UseVisualStyleBackColor = false;
            BAceptar.Click += BAceptar_Click;
            // 
            // BCancelar
            // 
            BCancelar.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            BCancelar.BackColor = Color.FromArgb(229, 231, 235);
            BCancelar.Cursor = Cursors.Hand;
            BCancelar.Enabled = false;
            BCancelar.FlatAppearance.BorderSize = 0;
            BCancelar.FlatAppearance.MouseDownBackColor = Color.FromArgb(209, 213, 219);
            BCancelar.FlatAppearance.MouseOverBackColor = Color.FromArgb(209, 213, 219);
            BCancelar.FlatStyle = FlatStyle.Flat;
            BCancelar.Font = new Font("Segoe UI Semibold", 10.5F);
            BCancelar.ForeColor = Color.FromArgb(31, 41, 55);
            BCancelar.Location = new Point(186, 638);
            BCancelar.Name = "BCancelar";
            BCancelar.Size = new Size(150, 38);
            BCancelar.TabIndex = 16;
            BCancelar.Text = "Cancelar";
            BCancelar.UseVisualStyleBackColor = false;
            BCancelar.Click += BCancelar_Click;
            // 
            // Producto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(243, 244, 246);
            ClientSize = new Size(1240, 810);
            Controls.Add(panel1);
            Controls.Add(panel5);
            ForeColor = Color.FromArgb(31, 41, 55);
            MinimumSize = new Size(1000, 760);
            Name = "Producto";
            Padding = new Padding(20);
            Text = "Productos";
            Load += Producto_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private DataGridView dataGridView1;
        private Panel panel5;
        private Panel panel1;
        private ToolTip toolTip1;
        private Button BLimpiar;
        private Button button1;
        private Button BProducto_agregar;
        private Button BModificar;
        private Button BEliminar;
        private Button BAceptar;
        private Button BCancelar;
        private ComboBox CBCategoria;
        private TextBox TBNombre;
        private Label LNombre;
        private Label LCategoria;
        private TextBox TBStock;
        private Label LStock;
        private TextBox TBVenta;
        private Label LVenta;
        private TextBox TBDescripcion;
        private Label LDescripcion;
        private ComboBox comboBox1;
        private ComboBox CBStockEstado;
        private Label LStockEstado;
        private Label label3;
        private Label label4;
        private TextBox textBox1;
        private Label LBusqueda;
        private Label LDatos;
        private DataGridViewTextBoxColumn id_producto;
        private DataGridViewTextBoxColumn nombre_producto;
        private DataGridViewTextBoxColumn descripcion_producto;
        private DataGridViewTextBoxColumn precio_producto;
        private DataGridViewTextBoxColumn producto_stock;
        private DataGridViewTextBoxColumn producto_categoria;
        private DataGridViewTextBoxColumn id_categoria;
        private DataGridViewTextBoxColumn id_estado;
    }
}