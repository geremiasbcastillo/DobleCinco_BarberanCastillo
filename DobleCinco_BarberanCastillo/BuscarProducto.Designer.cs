namespace DobleCinco_BarberanCastillo
{
    partial class BuscarProducto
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
            panelTitulo = new Panel();
            LTitulo = new Label();
            panelContenido = new Panel();
            dgvProductos = new DataGridView();
            panelDetalle = new Panel();
            LDetalle = new Label();
            LId = new Label();
            TBId = new TextBox();
            LNombre = new Label();
            TBNombre = new TextBox();
            LDescripcion = new Label();
            TBDescripcion = new TextBox();
            LPrecio = new Label();
            TBPrecio = new TextBox();
            LStock = new Label();
            TBStock = new TextBox();
            LCantidad = new Label();
            NUDCantidad = new NumericUpDown();
            panelPie = new Panel();
            BAceptar = new Button();
            BCancelar = new Button();
            panelTitulo.SuspendLayout();
            panelContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
            panelDetalle.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)NUDCantidad).BeginInit();
            panelPie.SuspendLayout();
            SuspendLayout();
            // 
            // panelTitulo
            // 
            panelTitulo.BackColor = Color.FromArgb(22, 101, 52);
            panelTitulo.Controls.Add(LTitulo);
            panelTitulo.Dock = DockStyle.Top;
            panelTitulo.Name = "panelTitulo";
            panelTitulo.Size = new Size(800, 56);
            panelTitulo.TabIndex = 0;
            // 
            // LTitulo
            // 
            LTitulo.AutoSize = true;
            LTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            LTitulo.ForeColor = Color.White;
            LTitulo.Location = new Point(16, 10);
            LTitulo.Name = "LTitulo";
            LTitulo.Size = new Size(188, 30);
            LTitulo.TabIndex = 0;
            LTitulo.Text = "Buscar producto";
            // 
            // panelContenido
            // 
            panelContenido.BackColor = Color.FromArgb(237, 247, 240);
            panelContenido.Controls.Add(dgvProductos);
            panelContenido.Dock = DockStyle.Fill;
            panelContenido.Name = "panelContenido";
            panelContenido.Padding = new Padding(12, 12, 12, 6);
            panelContenido.Size = new Size(800, 244);
            panelContenido.TabIndex = 1;
            // 
            // dgvProductos
            // 
            dgvProductos.AllowUserToAddRows = false;
            dgvProductos.AllowUserToDeleteRows = false;
            dgvProductos.AllowUserToResizeRows = false;
            dgvProductos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProductos.BackgroundColor = Color.White;
            dgvProductos.BorderStyle = BorderStyle.FixedSingle;
            dgvProductos.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(22, 101, 52);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(22, 101, 52);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvProductos.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProductos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvProductos.ColumnHeadersHeight = 36;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.Black;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(187, 230, 200);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvProductos.DefaultCellStyle = dataGridViewCellStyle2;
            dgvProductos.Dock = DockStyle.Fill;
            dgvProductos.EnableHeadersVisualStyles = false;
            dgvProductos.GridColor = Color.FromArgb(214, 237, 222);
            dgvProductos.MultiSelect = false;
            dgvProductos.Name = "dgvProductos";
            dgvProductos.ReadOnly = true;
            dgvProductos.RowHeadersVisible = false;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.ForeColor = Color.Black;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(187, 230, 200);
            dataGridViewCellStyle3.SelectionForeColor = Color.Black;
            dgvProductos.RowsDefaultCellStyle = dataGridViewCellStyle3;
            dgvProductos.RowTemplate.Height = 30;
            dgvProductos.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProductos.Size = new Size(776, 226);
            dgvProductos.TabIndex = 0;
            dgvProductos.SelectionChanged += dgvProductos_SelectionChanged;
            dgvProductos.CellDoubleClick += dgvProductos_CellDoubleClick;
            // 
            // panelDetalle (producto seleccionado)
            // 
            panelDetalle.BackColor = Color.White;
            panelDetalle.BorderStyle = BorderStyle.FixedSingle;
            panelDetalle.Controls.Add(LDetalle);
            panelDetalle.Controls.Add(LId);
            panelDetalle.Controls.Add(TBId);
            panelDetalle.Controls.Add(LNombre);
            panelDetalle.Controls.Add(TBNombre);
            panelDetalle.Controls.Add(LDescripcion);
            panelDetalle.Controls.Add(TBDescripcion);
            panelDetalle.Controls.Add(LPrecio);
            panelDetalle.Controls.Add(TBPrecio);
            panelDetalle.Controls.Add(LStock);
            panelDetalle.Controls.Add(TBStock);
            panelDetalle.Controls.Add(LCantidad);
            panelDetalle.Controls.Add(NUDCantidad);
            panelDetalle.Dock = DockStyle.Bottom;
            panelDetalle.Name = "panelDetalle";
            panelDetalle.Size = new Size(800, 150);
            panelDetalle.TabIndex = 3;
            // 
            // LDetalle
            // 
            LDetalle.AutoSize = true;
            LDetalle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            LDetalle.ForeColor = Color.FromArgb(22, 101, 52);
            LDetalle.Location = new Point(16, 8);
            LDetalle.Name = "LDetalle";
            LDetalle.Size = new Size(162, 20);
            LDetalle.TabIndex = 0;
            LDetalle.Text = "Producto seleccionado";
            // 
            // LId / TBId
            // 
            LId.AutoSize = true;
            LId.Font = new Font("Segoe UI", 9F);
            LId.ForeColor = Color.FromArgb(107, 114, 128);
            LId.Location = new Point(16, 36);
            LId.Name = "LId";
            LId.Size = new Size(19, 15);
            LId.TabIndex = 1;
            LId.Text = "ID";
            TBId.BackColor = Color.FromArgb(243, 244, 246);
            TBId.Font = new Font("Segoe UI", 10F);
            TBId.Location = new Point(16, 54);
            TBId.Name = "TBId";
            TBId.ReadOnly = true;
            TBId.Size = new Size(70, 25);
            TBId.TabStop = false;
            // 
            // LNombre / TBNombre
            // 
            LNombre.AutoSize = true;
            LNombre.Font = new Font("Segoe UI", 9F);
            LNombre.ForeColor = Color.FromArgb(107, 114, 128);
            LNombre.Location = new Point(98, 36);
            LNombre.Name = "LNombre";
            LNombre.Size = new Size(51, 15);
            LNombre.TabIndex = 2;
            LNombre.Text = "Nombre";
            TBNombre.BackColor = Color.FromArgb(243, 244, 246);
            TBNombre.Font = new Font("Segoe UI", 10F);
            TBNombre.Location = new Point(98, 54);
            TBNombre.Name = "TBNombre";
            TBNombre.ReadOnly = true;
            TBNombre.Size = new Size(250, 25);
            TBNombre.TabStop = false;
            // 
            // LDescripcion / TBDescripcion
            // 
            LDescripcion.AutoSize = true;
            LDescripcion.Font = new Font("Segoe UI", 9F);
            LDescripcion.ForeColor = Color.FromArgb(107, 114, 128);
            LDescripcion.Location = new Point(360, 36);
            LDescripcion.Name = "LDescripcion";
            LDescripcion.Size = new Size(69, 15);
            LDescripcion.TabIndex = 3;
            LDescripcion.Text = "Descripción";
            TBDescripcion.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            TBDescripcion.BackColor = Color.FromArgb(243, 244, 246);
            TBDescripcion.Font = new Font("Segoe UI", 10F);
            TBDescripcion.Location = new Point(360, 54);
            TBDescripcion.Name = "TBDescripcion";
            TBDescripcion.ReadOnly = true;
            TBDescripcion.Size = new Size(420, 25);
            TBDescripcion.TabStop = false;
            // 
            // LPrecio / TBPrecio
            // 
            LPrecio.AutoSize = true;
            LPrecio.Font = new Font("Segoe UI", 9F);
            LPrecio.ForeColor = Color.FromArgb(107, 114, 128);
            LPrecio.Location = new Point(16, 92);
            LPrecio.Name = "LPrecio";
            LPrecio.Size = new Size(40, 15);
            LPrecio.TabIndex = 4;
            LPrecio.Text = "Precio";
            TBPrecio.BackColor = Color.FromArgb(243, 244, 246);
            TBPrecio.Font = new Font("Segoe UI", 10F);
            TBPrecio.Location = new Point(16, 110);
            TBPrecio.Name = "TBPrecio";
            TBPrecio.ReadOnly = true;
            TBPrecio.Size = new Size(140, 25);
            TBPrecio.TabStop = false;
            // 
            // LStock / TBStock
            // 
            LStock.AutoSize = true;
            LStock.Font = new Font("Segoe UI", 9F);
            LStock.ForeColor = Color.FromArgb(107, 114, 128);
            LStock.Location = new Point(172, 92);
            LStock.Name = "LStock";
            LStock.Size = new Size(95, 15);
            LStock.TabIndex = 5;
            LStock.Text = "Stock disponible";
            TBStock.BackColor = Color.FromArgb(243, 244, 246);
            TBStock.Font = new Font("Segoe UI", 10F);
            TBStock.Location = new Point(172, 110);
            TBStock.Name = "TBStock";
            TBStock.ReadOnly = true;
            TBStock.Size = new Size(140, 25);
            TBStock.TabStop = false;
            // 
            // LCantidad / NUDCantidad (único campo editable)
            // 
            LCantidad.AutoSize = true;
            LCantidad.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            LCantidad.ForeColor = Color.FromArgb(22, 101, 52);
            LCantidad.Location = new Point(328, 92);
            LCantidad.Name = "LCantidad";
            LCantidad.Size = new Size(55, 15);
            LCantidad.TabIndex = 6;
            LCantidad.Text = "Cantidad";
            NUDCantidad.Font = new Font("Segoe UI", 10F);
            NUDCantidad.Location = new Point(328, 110);
            NUDCantidad.Maximum = new decimal(new int[] { 1, 0, 0, 0 });
            NUDCantidad.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            NUDCantidad.Name = "NUDCantidad";
            NUDCantidad.Size = new Size(110, 25);
            NUDCantidad.TabIndex = 0;
            NUDCantidad.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // panelPie
            // 
            panelPie.BackColor = Color.FromArgb(237, 247, 240);
            panelPie.Controls.Add(BAceptar);
            panelPie.Controls.Add(BCancelar);
            panelPie.Dock = DockStyle.Bottom;
            panelPie.Name = "panelPie";
            panelPie.Size = new Size(800, 60);
            panelPie.TabIndex = 2;
            // 
            // BAceptar
            // 
            BAceptar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BAceptar.BackColor = Color.FromArgb(22, 101, 52);
            BAceptar.Cursor = Cursors.Hand;
            BAceptar.FlatAppearance.BorderSize = 0;
            BAceptar.FlatStyle = FlatStyle.Flat;
            BAceptar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BAceptar.ForeColor = Color.White;
            BAceptar.Location = new Point(500, 12);
            BAceptar.Name = "BAceptar";
            BAceptar.Size = new Size(154, 36);
            BAceptar.TabIndex = 1;
            BAceptar.Text = "Agregar a la venta";
            BAceptar.UseVisualStyleBackColor = false;
            BAceptar.Click += BAceptar_Click;
            // 
            // BCancelar
            // 
            BCancelar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BCancelar.BackColor = Color.White;
            BCancelar.Cursor = Cursors.Hand;
            BCancelar.FlatAppearance.BorderColor = Color.FromArgb(22, 101, 52);
            BCancelar.FlatAppearance.BorderSize = 1;
            BCancelar.FlatStyle = FlatStyle.Flat;
            BCancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            BCancelar.ForeColor = Color.FromArgb(22, 101, 52);
            BCancelar.Location = new Point(666, 12);
            BCancelar.Name = "BCancelar";
            BCancelar.Size = new Size(110, 36);
            BCancelar.TabIndex = 2;
            BCancelar.Text = "Cancelar";
            BCancelar.UseVisualStyleBackColor = false;
            BCancelar.Click += BCancelar_Click;
            // 
            // BuscarProducto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 247, 240);
            ClientSize = new Size(800, 510);
            Controls.Add(panelContenido);
            Controls.Add(panelDetalle);
            Controls.Add(panelPie);
            Controls.Add(panelTitulo);
            MinimumSize = new Size(700, 520);
            Name = "BuscarProducto";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Buscar producto";
            Load += BuscarProducto_Load;
            panelTitulo.ResumeLayout(false);
            panelTitulo.PerformLayout();
            panelContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            panelDetalle.ResumeLayout(false);
            panelDetalle.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)NUDCantidad).EndInit();
            panelPie.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTitulo;
        private Label LTitulo;
        private Panel panelContenido;
        private DataGridView dgvProductos;
        private Panel panelDetalle;
        private Label LDetalle;
        private Label LId;
        private TextBox TBId;
        private Label LNombre;
        private TextBox TBNombre;
        private Label LDescripcion;
        private TextBox TBDescripcion;
        private Label LPrecio;
        private TextBox TBPrecio;
        private Label LStock;
        private TextBox TBStock;
        private Label LCantidad;
        private NumericUpDown NUDCantidad;
        private Panel panelPie;
        private Button BAceptar;
        private Button BCancelar;
    }
}