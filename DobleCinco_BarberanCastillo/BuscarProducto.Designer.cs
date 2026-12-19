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
            panelPie = new Panel();
            BAceptar = new Button();
            BCancelar = new Button();
            panelTitulo.SuspendLayout();
            panelContenido.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProductos).BeginInit();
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
            panelContenido.Padding = new Padding(12);
            panelContenido.Size = new Size(800, 334);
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
            dgvProductos.Size = new Size(776, 310);
            dgvProductos.TabIndex = 0;
            dgvProductos.CellDoubleClick += dgvProductos_CellDoubleClick;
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
            BAceptar.Location = new Point(544, 12);
            BAceptar.Name = "BAceptar";
            BAceptar.Size = new Size(110, 36);
            BAceptar.TabIndex = 0;
            BAceptar.Text = "Aceptar";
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
            BCancelar.TabIndex = 1;
            BCancelar.Text = "Cancelar";
            BCancelar.UseVisualStyleBackColor = false;
            BCancelar.Click += BCancelar_Click;
            // 
            // BuscarProducto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(237, 247, 240);
            ClientSize = new Size(800, 450);
            Controls.Add(panelContenido);
            Controls.Add(panelPie);
            Controls.Add(panelTitulo);
            MinimumSize = new Size(560, 360);
            Name = "BuscarProducto";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Buscar producto";
            Load += BuscarProducto_Load;
            panelTitulo.ResumeLayout(false);
            panelTitulo.PerformLayout();
            panelContenido.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvProductos).EndInit();
            panelPie.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTitulo;
        private Label LTitulo;
        private Panel panelContenido;
        private DataGridView dgvProductos;
        private Panel panelPie;
        private Button BAceptar;
        private Button BCancelar;
    }
}